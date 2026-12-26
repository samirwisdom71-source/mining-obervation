using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.Web.Hub;

namespace MiningObservatory.Web.Services.Portal;

/// <summary>Polls DB for new notifications and pushes to portal SignalR clients.</summary>
public sealed class PortalNotificationPoller : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<PortalNotificationPoller> _logger;
    private int _lastNotificationId;

    public PortalNotificationPoller(IServiceScopeFactory scopes, ILogger<PortalNotificationPoller> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        using (var scope = _scopes.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
            _lastNotificationId = await db.Notifications.MaxAsync(n => (int?)n.Id, stoppingToken) ?? 0;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Notification poll failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(12), stoppingToken);
        }
    }

    private async Task PollOnceAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var hub = scope.ServiceProvider.GetRequiredService<IHubContext<PortalNotificationHub>>();

        var latest = await db.Notifications
            .OrderByDescending(n => n.Id)
            .Select(n => new { n.Id, n.Title, n.Message, n.CreatedAt, n.ActionUrl, n.Type })
            .FirstOrDefaultAsync(cancellationToken);

        if (latest is null || latest.Id <= _lastNotificationId)
            return;

        _lastNotificationId = latest.Id;
        await hub.Clients.Group(PortalNotificationGroups.Admins).SendAsync(
            "ReceiveNotification",
            new
            {
                latest.Title,
                latest.Message,
                latest.CreatedAt,
                latest.ActionUrl,
                latest.Type,
                IsRead = false
            },
            cancellationToken);

        _logger.LogDebug("Broadcast notification {Id} to portal admins", latest.Id);
    }
}
