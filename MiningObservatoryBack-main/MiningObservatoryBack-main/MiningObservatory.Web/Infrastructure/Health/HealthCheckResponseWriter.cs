using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MiningObservatory.Web.Infrastructure.Health;

public static class HealthCheckResponseWriter
{
    public static Task WriteMinimalAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            status = "Healthy",
            utc = DateTime.UtcNow.ToString("O")
        }));
    }

    public static Task WriteDetailedAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var env = context.RequestServices.GetService<IWebHostEnvironment>();

        // Degraded = app is serving (e.g. optional folders/config). Only Unhealthy is a gate failure.
        context.Response.StatusCode = report.Status switch
        {
            HealthStatus.Unhealthy => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status200OK
        };

        var payload = new
        {
            status = report.Status.ToString(),
            application = "MiningObservatory.Web",
            environment = env?.EnvironmentName ?? "unknown",
            utc = DateTime.UtcNow.ToString("O"),
            database = report.Entries.TryGetValue("database", out var db)
                ? db.Status.ToString()
                : "Unknown",
            totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = SanitizeDescription(e.Value.Description),
                durationMs = Math.Round(e.Value.Duration.TotalMilliseconds, 2)
            })
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string? SanitizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return description;
        // Never echo connection strings / absolute paths in health payloads.
        if (description.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)
            || description.Contains("Password=", StringComparison.OrdinalIgnoreCase)
            || description.Contains(":\\", StringComparison.Ordinal))
            return "Details withheld.";
        return description;
    }
}
