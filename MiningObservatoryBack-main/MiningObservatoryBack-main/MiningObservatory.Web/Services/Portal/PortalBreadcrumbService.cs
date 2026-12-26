using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalBreadcrumbService : IPortalBreadcrumbService
{
    private readonly List<BreadcrumbItem> _items = [];

    public IReadOnlyList<BreadcrumbItem> Items => _items;
    public event Action? OnChange;

    public void Set(params BreadcrumbItem[] items)
    {
        _items.Clear();
        _items.AddRange(items);
        OnChange?.Invoke();
    }

    public void Push(BreadcrumbItem item)
    {
        _items.Add(item);
        OnChange?.Invoke();
    }

    public void Clear()
    {
        _items.Clear();
        OnChange?.Invoke();
    }
}
