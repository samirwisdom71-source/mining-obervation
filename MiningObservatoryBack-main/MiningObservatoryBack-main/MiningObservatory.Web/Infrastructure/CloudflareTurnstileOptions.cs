namespace MiningObservatory.Web.Infrastructure;

public class CloudflareTurnstileOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public string SiteKey { get; set; } = string.Empty;
}

public class TurnstileResponse
{
    public bool success { get; set; }
}
