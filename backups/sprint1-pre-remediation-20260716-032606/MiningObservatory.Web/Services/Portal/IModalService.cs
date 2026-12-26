using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IModalService
{
    ModalRequest? Current { get; }
    ConfirmDialogOptions? PendingConfirm { get; }
    event Action? OnChange;
    void Show(ModalRequest request);
    void Close();
    Task<bool> ConfirmAsync(ConfirmDialogOptions options);
    void CompleteConfirm(bool result);
}
