using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IToastService
{
    IReadOnlyList<ToastMessage> Messages { get; }
    event Action? OnChange;
    void Show(string message, ToastLevel level = ToastLevel.Info, int durationMs = 5000);
    void Success(string message);
    void Warning(string message);
    void Error(string message);
    void Remove(Guid id);
}
