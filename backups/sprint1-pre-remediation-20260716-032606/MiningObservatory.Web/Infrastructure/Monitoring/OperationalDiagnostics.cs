namespace MiningObservatory.Web.Infrastructure.Monitoring;

public sealed class OperationalDiagnostics : IOperationalDiagnostics
{
    private readonly ILogger<OperationalDiagnostics> _logger;

    public OperationalDiagnostics(ILogger<OperationalDiagnostics> logger) => _logger = logger;

    public void LogPortalException(Exception ex, string? component = null) =>
        _logger.LogError(ex, "PORTAL_EXCEPTION Component={Component}", component ?? "unknown");

    public void LogSignalRState(string hub, string state, string? detail = null) =>
        _logger.LogInformation("SIGNALR hub={Hub} state={State} {Detail}", hub, state, detail);

    public void LogUploadFailure(string folder, string? fileName, string reason) =>
        _logger.LogWarning("UPLOAD_FAIL folder={Folder} file={File} reason={Reason}", folder, fileName, reason);

    public void LogUnhandledRequest(string path, int statusCode, string? message) =>
        _logger.LogWarning("HTTP_ERROR path={Path} status={Status} message={Message}", path, statusCode, message);
}
