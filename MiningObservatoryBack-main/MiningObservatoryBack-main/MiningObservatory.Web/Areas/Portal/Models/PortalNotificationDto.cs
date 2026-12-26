namespace MiningObservatory.Web.Areas.Portal.Models;

public sealed class PortalNotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
    public string? LinkUrl { get; set; }
    public string? Type { get; set; }
}

public enum PortalConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Failed
}
