using System.Diagnostics;

namespace MiningObservatory.Web.Infrastructure.Middleware;

/// <summary>
/// Adds correlation IDs and structured timing logs for slow public requests.
/// </summary>
public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    private const int SlowRequestThresholdMs = 3000;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Activity.Current?.Id ?? context.TraceIdentifier;
        if (!context.Response.HasStarted)
            context.Response.Headers["X-Correlation-Id"] = correlationId;

        var sw = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            sw.Stop();
            context.Response.Headers["X-Response-Time-Ms"] = sw.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        try
        {
            await next(context);
        }
        finally
        {
            if (sw.IsRunning)
                sw.Stop();
            var elapsed = sw.ElapsedMilliseconds;

            if (elapsed >= SlowRequestThresholdMs)
            {
                logger.LogWarning(
                    "Slow request {Method} {Path} status={StatusCode} elapsedMs={ElapsedMs} correlationId={CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    elapsed,
                    correlationId);
            }
            else if (context.Request.Path.StartsWithSegments("/Public"))
            {
                logger.LogDebug(
                    "Public request {Method} {Path} status={StatusCode} elapsedMs={ElapsedMs}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    elapsed);
            }
        }
    }
}
