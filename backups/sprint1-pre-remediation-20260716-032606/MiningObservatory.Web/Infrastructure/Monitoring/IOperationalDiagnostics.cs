namespace MiningObservatory.Web.Infrastructure.Monitoring;

public interface IOperationalDiagnostics
{
    void LogPortalException(Exception ex, string? component = null);
    void LogSignalRState(string hub, string state, string? detail = null);
    void LogUploadFailure(string folder, string? fileName, string reason);
    void LogUnhandledRequest(string path, int statusCode, string? message);
}
