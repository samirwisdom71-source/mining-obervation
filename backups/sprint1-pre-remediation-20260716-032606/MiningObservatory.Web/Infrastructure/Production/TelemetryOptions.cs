namespace MiningObservatory.Web.Infrastructure.Production;

/// <summary>Application Insights / OpenTelemetry scaffold — set ConnectionString in production secrets.</summary>
public sealed class TelemetryOptions
{
    public const string SectionName = "ApplicationInsights";

    public bool Enabled { get; set; }
    public string? ConnectionString { get; set; }
    public string ServiceName { get; set; } = "MiningObservatory.Web";
}
