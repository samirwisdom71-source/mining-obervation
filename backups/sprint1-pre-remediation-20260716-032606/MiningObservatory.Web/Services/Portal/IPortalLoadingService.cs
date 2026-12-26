namespace MiningObservatory.Web.Services.Portal;

public interface IPortalLoadingService
{
    bool IsLoading { get; }
    string? Message { get; }
    event Action? OnChange;
    void Show(string? message = null);
    void Hide();
}
