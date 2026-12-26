namespace MiningObservatory.Web.Infrastructure.Audit;

/// <summary>Structured audit scaffold — extend to persist to DB or Application Insights.</summary>
public sealed class AuditLogService : IAuditLogService
{
    private readonly ILogger<AuditLogService> _logger;
    private readonly IHttpContextAccessor _http;

    public AuditLogService(ILogger<AuditLogService> logger, IHttpContextAccessor http)
    {
        _logger = logger;
        _http = http;
    }

    public Task LogAsync(string action, string entity, string? entityId, string? userId, string? detail = null, CancellationToken cancellationToken = default)
    {
        var ip = _http.HttpContext?.Connection.RemoteIpAddress?.ToString();
        _logger.LogInformation(
            "AUDIT {Action} {Entity} {EntityId} User={UserId} IP={IP} {Detail}",
            action, entity, entityId, userId ?? "anonymous", ip, detail);
        return Task.CompletedTask;
    }
}
