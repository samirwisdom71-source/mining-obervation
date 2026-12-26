using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.Web.Infrastructure.Production;
using MiningObservatory.Web.Infrastructure.Qa;
using MiningObservatory.Web.Services.Portal;

namespace MiningObservatory.Web.Controllers;

/// <summary>QA/UAT JSON helpers — enable via FeatureFlags:EnableQaEndpoints (staging only).</summary>
[Route("qa")]
public sealed class QaController : Controller
{
    private readonly FeatureFlagsOptions _flags;
    private readonly IRouteVerificationService _routes;
    private readonly IPortalAuthVerificationService _auth;
    private readonly IUploadVerificationService _uploads;
    private readonly ILocalizationVerificationService _localization;
    private readonly IPortalNotificationService _notifications;

    public QaController(
        IOptions<FeatureFlagsOptions> flags,
        IRouteVerificationService routes,
        IPortalAuthVerificationService auth,
        IUploadVerificationService uploads,
        ILocalizationVerificationService localization,
        IPortalNotificationService notifications)
    {
        _flags = flags.Value;
        _routes = routes;
        _auth = auth;
        _uploads = uploads;
        _localization = localization;
        _notifications = notifications;
    }

    private IActionResult? Gate()
    {
        if (_flags.EnableQaEndpoints || HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            return null;
        return NotFound();
    }

    [HttpGet("routes")]
    public IActionResult Routes() => Gate() ?? Json(_routes.BuildReport());

    [HttpGet("auth")]
    public IActionResult Auth() => Gate() ?? Json(_auth.BuildReport());

    [HttpGet("uploads")]
    public IActionResult Uploads() => Gate() ?? Json(_uploads.BuildReport());

    [HttpGet("localization")]
    public IActionResult Localization() => Gate() ?? Json(_localization.BuildReport());

    [HttpGet("signalr")]
    public IActionResult SignalR() => Gate() ?? Json(new
    {
        connectionState = _notifications.ConnectionState.ToString(),
        unreadCount = _notifications.UnreadCount,
        notificationCount = _notifications.Notifications.Count
    });
}
