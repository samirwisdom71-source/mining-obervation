using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.BLL.Services;
using MiningObservatory.Web.Areas.Portal.Models;
using MiningObservatory.Web.Infrastructure.Monitoring;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalNotificationService : IPortalNotificationService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpContextAccessor _http;
    private readonly IToastService _toasts;
    private readonly IPortalJwtBridgeService _jwtBridge;
    private readonly AppSettings _appSettings;
    private readonly ILogger<PortalNotificationService> _logger;
    private readonly IOperationalDiagnostics _diagnostics;
    private readonly List<PortalNotificationDto> _items = [];
    private HubConnection? _localHub;
    private HubConnection? _apiHub;
    private Timer? _pollTimer;
    private int _lastUnread;
    private volatile bool _disposing;

    public PortalNotificationService(
        IServiceScopeFactory scopeFactory,
        IHttpContextAccessor http,
        IToastService toasts,
        IPortalJwtBridgeService jwtBridge,
        IOptions<AppSettings> appSettings,
        ILogger<PortalNotificationService> logger,
        IOperationalDiagnostics diagnostics)
    {
        _scopeFactory = scopeFactory;
        _http = http;
        _toasts = toasts;
        _jwtBridge = jwtBridge;
        _appSettings = appSettings.Value;
        _logger = logger;
        _diagnostics = diagnostics;
    }

    public PortalConnectionState ConnectionState { get; private set; } = PortalConnectionState.Disconnected;
    public int UnreadCount => _items.Count(n => !n.IsRead);
    public IReadOnlyList<PortalNotificationDto> Notifications => _items;
    public event Action? OnChange;

    public async Task StartConnectionAsync(CancellationToken cancellationToken = default)
    {
        if (ConnectionState == PortalConnectionState.Connected)
            return;

        ConnectionState = PortalConnectionState.Connecting;
        Notify();

        await RefreshFromApiAsync(cancellationToken);

        try
        {
            var request = _http.HttpContext?.Request;
            if (request is not null)
            {
                var localUrl = $"{request.Scheme}://{request.Host}/hubs/portal-notifications";
                var hubBuilder = new HubConnectionBuilder()
                    .WithUrl(localUrl, options =>
                    {
                        var cookie = request.Headers.Cookie.ToString();
                        if (!string.IsNullOrEmpty(cookie))
                            options.Headers.Add("Cookie", cookie);
                    })
                    .WithAutomaticReconnect();
                _localHub = hubBuilder.Build();

                _localHub.On<JsonElement>("ReceiveNotification", HandlePushPayload);
                _localHub.Reconnected += connectionId =>
                {
                    _ = RefreshFromApiAsync();
                    return Task.CompletedTask;
                };
                await _localHub.StartAsync(cancellationToken);
            }

            await TryConnectApiHubAsync(cancellationToken);
            ConnectionState = PortalConnectionState.Connected;
            _diagnostics.LogSignalRState("portal-notifications", "Connected");
            _pollTimer = new Timer(_ => _ = PollUnreadAsync(), null, TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(20));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Portal notification hub connection failed");
            ConnectionState = PortalConnectionState.Failed;
            _diagnostics.LogSignalRState("portal-notifications", "Failed", ex.Message);
        }

        Notify();
    }

    private async Task TryConnectApiHubAsync(CancellationToken cancellationToken)
    {
        var apiHub = BuildApiHubUrl();
        if (string.IsNullOrEmpty(apiHub)) return;

        var token = await _jwtBridge.GetAccessTokenForCurrentUserAsync(cancellationToken);
        if (string.IsNullOrEmpty(token)) return;

        try
        {
            _apiHub = new HubConnectionBuilder()
                .WithUrl(apiHub, o => o.AccessTokenProvider = () => Task.FromResult<string?>(token))
                .WithAutomaticReconnect()
                .Build();
            _apiHub.On<JsonElement>("ReceiveNotification", HandlePushPayload);
            await _apiHub.StartAsync(cancellationToken);
            _logger.LogInformation("Connected to API notification hub");
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "API hub unavailable; using local hub + polling");
        }
    }

    public async Task StopConnectionAsync()
    {
        _pollTimer?.Dispose();
        _pollTimer = null;
        if (_localHub is not null) await _localHub.DisposeAsync();
        if (_apiHub is not null) await _apiHub.DisposeAsync();
        _localHub = null;
        _apiHub = null;
        ConnectionState = PortalConnectionState.Disconnected;
        Notify();
    }

    public async Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (!string.IsNullOrEmpty(userId))
        {
            using var scope = _scopeFactory.CreateScope();
            var notifications = scope.ServiceProvider.GetRequiredService<NotificationService>();
            await notifications.MarkAsReadAsync(notificationId, userId);
        }

        var item = _items.FirstOrDefault(n => n.Id == notificationId);
        if (item is not null)
            item.IsRead = true;
        Notify();
    }

    public async Task MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (!string.IsNullOrEmpty(userId))
        {
            using var scope = _scopeFactory.CreateScope();
            var notifications = scope.ServiceProvider.GetRequiredService<NotificationService>();
            await notifications.MarkAllAsReadAsync(userId);
        }

        foreach (var item in _items)
            item.IsRead = true;
        _lastUnread = 0;
        Notify();
    }

    public async Task RefreshFromApiAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
            return;

        using var scope = _scopeFactory.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<NotificationService>();
        var list = await notifications.GetAllNotificationsForUserAsync(userId, 1, 20);
        _items.Clear();
        foreach (var n in list)
        {
            _items.Add(new PortalNotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                CreatedAt = n.CreatedAt,
                IsRead = n.IsRead,
                LinkUrl = MapActionUrl(n.ActionUrl),
                Type = n.Type
            });
        }

        _lastUnread = UnreadCount;
        Notify();
    }

    private async Task PollUnreadAsync()
    {
        try
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return;

            using var scope = _scopeFactory.CreateScope();
            var notifications = scope.ServiceProvider.GetRequiredService<NotificationService>();
            var count = await notifications.GetUnreadNotificationCountAsync(userId);
            if (count > _lastUnread)
            {
                await RefreshFromApiAsync();
                var newest = _items.FirstOrDefault(n => !n.IsRead);
                if (newest is not null)
                    _toasts.Show(newest.Title, ToastLevel.Info);
            }
            _lastUnread = count;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Notification poll skipped");
        }
    }

    private void HandlePushPayload(JsonElement payload)
    {
        try
        {
            var title = payload.TryGetProperty("Title", out var t) ? t.GetString() : "إشعار";
            var message = payload.TryGetProperty("Message", out var m) ? m.GetString() : title;
            var actionUrl = payload.TryGetProperty("ActionUrl", out var a) ? a.GetString() : null;
            var type = payload.TryGetProperty("Type", out var ty) ? ty.GetString() : null;

            _items.Insert(0, new PortalNotificationDto
            {
                Id = _items.Count > 0 ? _items.Max(x => x.Id) + 1 : 1,
                Title = title ?? "Notification",
                Message = message ?? "",
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                LinkUrl = MapActionUrl(actionUrl),
                Type = type
            });
            _toasts.Show(title ?? "إشعار جديد", ToastLevel.Info);
            Notify();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to parse notification payload");
        }
    }

    private string? GetUserId() =>
        _http.HttpContext?.User?.FindFirstValue("uid")
        ?? _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    private string? BuildApiHubUrl()
    {
        var api = _appSettings.ApiUrl?.TrimEnd('/');
        return string.IsNullOrEmpty(api) ? null : $"{api}/hubs/notifications";
    }

    private static string? MapActionUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (url.Contains("inquir", StringComparison.OrdinalIgnoreCase))
            return "/portal/inquiriesList";
        if (url.Contains("company", StringComparison.OrdinalIgnoreCase))
            return "/portal/company-management";
        return url.StartsWith('/') ? url : "/" + url;
    }

    private void Notify()
    {
        if (_disposing) return;
        OnChange?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        _disposing = true;
        await StopConnectionAsync();
    }
}
