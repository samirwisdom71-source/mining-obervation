namespace MiningObservatory.Web.Infrastructure.Production;

public sealed class WebProductionOptions
{
    public const string SectionName = "WebProduction";

    public bool EnforceHttps { get; set; } = true;
    public bool UseForwardedHeaders { get; set; } = true;
    public string[] KnownProxies { get; set; } = [];
}
