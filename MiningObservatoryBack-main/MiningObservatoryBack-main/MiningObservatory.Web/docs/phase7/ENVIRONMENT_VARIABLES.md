# Environment Variables — MiningObservatory.Web

Override `appsettings.Production.json` placeholders via environment or Azure App Configuration.

| Variable | Maps to | Required | Notes |
|----------|---------|----------|-------|
| `ConnectionStrings__DefaultConnection` | SQL Server | Yes | Same DB as legacy API |
| `AppSettings__ApiUrl` | Media/API base | Yes | e.g. `https://api.example.com/` |
| `AppSettings__ClientUrl` | Public URL | Yes | e.g. `https://marsad.example.com/` |
| `JWT__Key` | Symmetric key | Yes | Match API for SignalR JWT bridge |
| `AlgoliaConfig__AppId` | Algolia | Yes (search) | |
| `AlgoliaConfig__SearchAPIKey` | Algolia | Yes (search) | Search-only key |
| `EmailSettings__MailPassword` | SMTP | If email used | Use secret store |
| `CloudflareTurnstile__SecretKey` | Captcha | If forms use Turnstile | |
| `ApplicationInsights__ConnectionString` | Telemetry | Optional | Enable `FeatureFlags:EnableTelemetry` |
| `FeatureFlags__EnableQaEndpoints` | QA routes | Staging only | `true` for UAT |
| `FeatureFlags__EnableLegacyCoexistence` | Cutover | Optional | `true` during parallel run |
| `WebProduction__KnownProxies` | Proxy | Behind LB | Comma-separated IPs |

## ASP.NET Core

| Variable | Purpose |
|----------|---------|
| `ASPNETCORE_ENVIRONMENT` | `Production` / `Staging` |
| `ASPNETCORE_URLS` | Bind URLs e.g. `http://0.0.0.0:5102` |
