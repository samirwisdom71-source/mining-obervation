using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public sealed class ToastService : IToastService
{
    private readonly List<ToastMessage> _messages = [];

    public IReadOnlyList<ToastMessage> Messages => _messages;
    public event Action? OnChange;

    public void Show(string message, ToastLevel level = ToastLevel.Info, int durationMs = 5000)
    {
        _messages.Add(new ToastMessage { Message = message, Level = level, DurationMs = durationMs });
        OnChange?.Invoke();
    }

    public void Success(string message) => Show(message, ToastLevel.Success);

    public void Warning(string message) => Show(message, ToastLevel.Warning);

    public void Error(string message) => Show(message, ToastLevel.Danger);

    public void Remove(Guid id)
    {
        _messages.RemoveAll(m => m.Id == id);
        OnChange?.Invoke();
    }
}
