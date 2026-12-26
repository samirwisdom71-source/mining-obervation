namespace MiningObservatory.Web.Infrastructure.Audit;

public interface IAuditLogService
{
    Task LogAsync(string action, string entity, string? entityId, string? userId, string? detail = null, CancellationToken cancellationToken = default);
}
