using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalBreadcrumbService
{
    IReadOnlyList<BreadcrumbItem> Items { get; }
    event Action? OnChange;
    void Set(params BreadcrumbItem[] items);
    void Push(BreadcrumbItem item);
    void Clear();
}
