using MiningObservatory.Web.Infrastructure.Production;

namespace MiningObservatory.Web.ViewModels.Status;

public sealed class AppStatusViewModel
{
    public string ApplicationName { get; set; } = "MiningObservatory.Web";
    public string Environment { get; set; } = "";
    public string OverallStatus { get; set; } = "";
    public DateTime ServerTimeUtc { get; set; }
    public string? ApiUrl { get; set; }
    public IReadOnlyList<HealthCheckDisplayItem> Checks { get; set; } = [];
    public FeatureFlagsOptions FeatureFlags { get; set; } = new();
}

public sealed class HealthCheckDisplayItem
{
    public string Name { get; set; } = "";
    public string Status { get; set; } = "";
    public string? Description { get; set; }
    public double DurationMs { get; set; }
}
