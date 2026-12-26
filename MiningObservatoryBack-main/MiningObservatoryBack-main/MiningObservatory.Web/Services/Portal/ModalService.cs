using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public sealed class ModalService : IModalService
{
    private TaskCompletionSource<bool>? _confirmTcs;

    public ModalRequest? Current { get; private set; }
    public ConfirmDialogOptions? PendingConfirm { get; private set; }
    public event Action? OnChange;

    public void Show(ModalRequest request)
    {
        Current = request;
        OnChange?.Invoke();
    }

    public void Close()
    {
        Current = null;
        OnChange?.Invoke();
    }

    public Task<bool> ConfirmAsync(ConfirmDialogOptions options)
    {
        PendingConfirm = options;
        _confirmTcs = new TaskCompletionSource<bool>();
        OnChange?.Invoke();
        return _confirmTcs.Task;
    }

    public void CompleteConfirm(bool result)
    {
        PendingConfirm = null;
        OnChange?.Invoke();
        _confirmTcs?.TrySetResult(result);
        _confirmTcs = null;
    }
}
