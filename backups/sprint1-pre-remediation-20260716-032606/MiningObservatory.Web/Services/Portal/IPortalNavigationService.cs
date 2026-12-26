using MiningObservatory.Web.Areas.Portal.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalNavigationService
{
    IReadOnlyList<PortalNavItem> GetMenuItems(bool isRtl);
    IReadOnlyList<PortalNavItem> GetFlatMenuItems(bool isRtl);
    bool IsActive(string href, string currentPath);
    bool IsGroupActive(PortalNavItem item, string currentPath);
}
