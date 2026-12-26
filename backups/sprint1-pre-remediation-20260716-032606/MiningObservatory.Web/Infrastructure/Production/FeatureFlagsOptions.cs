namespace MiningObservatory.Web.Infrastructure.Production;

public sealed class FeatureFlagsOptions
{
    public const string SectionName = "FeatureFlags";

    /// <summary>Expose /qa/* JSON diagnostics (disable in production unless UAT).</summary>
    public bool EnableQaEndpoints { get; set; }

    /// <summary>When true, legacy Angular host may run behind reverse proxy alongside this app.</summary>
    public bool EnableLegacyCoexistence { get; set; }

    /// <summary>Register OpenTelemetry / App Insights exporters when package and key are configured.</summary>
    public bool EnableTelemetry { get; set; }

    /// <summary>Detailed SignalR connection logs in portal diagnostics.</summary>
    public bool EnableSignalRDiagnostics { get; set; } = true;
}
