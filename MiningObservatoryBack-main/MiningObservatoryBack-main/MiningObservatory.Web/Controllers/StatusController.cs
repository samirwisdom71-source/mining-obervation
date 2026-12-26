using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure.Production;
using MiningObservatory.Web.ViewModels.Status;

namespace MiningObservatory.Web.Controllers;

[Route("status")]
public sealed class StatusController : Controller
{
    private readonly HealthCheckService _health;
    private readonly IWebHostEnvironment _env;
    private readonly AppSettings _appSettings;
    private readonly FeatureFlagsOptions _flags;

    public StatusController(
        HealthCheckService health,
        IWebHostEnvironment env,
        IOptions<AppSettings> appSettings,
        IOptions<FeatureFlagsOptions> flags)
    {
        _health = health;
        _env = env;
        _appSettings = appSettings.Value;
        _flags = flags.Value;
    }

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var report = await _health.CheckHealthAsync(cancellationToken);
        var model = new AppStatusViewModel
        {
            ApplicationName = "MiningObservatory.Web",
            Environment = _env.EnvironmentName,
            OverallStatus = report.Status.ToString(),
            ServerTimeUtc = DateTime.UtcNow,
            ApiUrl = _appSettings.ApiUrl,
            Checks = report.Entries.Select(e => new HealthCheckDisplayItem
            {
                Name = e.Key,
                Status = e.Value.Status.ToString(),
                Description = e.Value.Description,
                DurationMs = e.Value.Duration.TotalMilliseconds
            }).ToList(),
            FeatureFlags = _flags
        };
        return View(model);
    }
}
