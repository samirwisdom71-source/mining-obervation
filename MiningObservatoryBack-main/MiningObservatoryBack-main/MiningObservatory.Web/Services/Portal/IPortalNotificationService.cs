using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalNotificationService : IAsyncDisposable
{
    PortalConnectionState ConnectionState { get; }
    int UnreadCount { get; }
    IReadOnlyList<PortalNotificationDto> Notifications { get; }
    event Action? OnChange;
    Task StartConnectionAsync(CancellationToken cancellationToken = default);
    Task StopConnectionAsync();
    Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(CancellationToken cancellationToken = default);
    Task RefreshFromApiAsync(CancellationToken cancellationToken = default);
}
