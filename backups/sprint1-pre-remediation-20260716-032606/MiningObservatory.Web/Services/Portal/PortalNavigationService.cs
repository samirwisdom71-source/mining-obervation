using MiningObservatory.Web.Areas.Portal.Models;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalNavigationService : IPortalNavigationService
{
    private static readonly PortalNavItem[] Menu =
    [
        Group("dashboard", "الرئيسية", "Home", "bi-grid", [AuthRoles.Admin, AuthRoles.DataEntry],
        [
            Child("hero", "صفحة الهبوط", "Landing page", "/portal/heroSection", "bi-play-circle"),
            Child("mining-numbers", "أرقام وبيانات قطاع التعدين", "Mining sector figures and data", "/portal/mining-sector-numbers", "bi-bar-chart-line"),
            Child("licensed-years", "عدد المنشآت التعدينية المصرح لها في كل قطاع سنوات", "Licensed mining facilities by sector over the years", "/portal/licensed-mining-facilities-Years", "bi-calendar3"),
            Child("logistics", "بيانات شركات نقل التعدين", "Mining transport companies data", "/portal/logistics-management", "bi-truck")
        ]),
        Group("facilities", "البيانات المنشأت التعدينية", "Mining facilities data", "bi-building", [AuthRoles.Admin, AuthRoles.DataEntry],
        [
            Child("facility-header", "مقدمة الصفحة", "Page introduction", "/portal/facility-header-management", "bi-card-heading"),
            Child("licensed-sector", "عدد المنشآت التعدينية المصرح لها في كل قطاع سنوات", "Licensed mining facilities by sector over the years", "/portal/licensed-mining-facilities-Years", "bi-calendar3"),
            Child("by-activity", "تصنيف المنشآت التعدينية حسب النشاط", "Mining facilities classification by activity", "/portal/mining-facilities-byActivity", "bi-diagram-3"),
            Child("workforce", "القوة البشرية العاملة بقطاع التعدين", "Mining sector workforce", "/portal/mining-secto-workforce-management", "bi-people")
        ]),
        Nav("maps", "الخرائط", "Maps", "/portal/maps-management-list", "bi-map", [AuthRoles.Admin, AuthRoles.DataEntry]),
        Group("minerals", "بيانات المواد", "Material data", "bi-gem", [AuthRoles.Admin, AuthRoles.DataEntry],
        [
            Child("minerals-header", "مقدمة الصفحة", "Page introduction", "/portal/minerals-header-management", "bi-card-heading"),
            Child("raw-materials", "خامات إمارة الفجيرة", "Fujairah emirate raw materials", "/portal/raw-materials", "bi-box-seam"),
            Child("mineral-list", "الخامات المعدنية والصخور والصناعية في إمارة الفجيرة", "Metallic, rock and industrial materials in Fujairah", "/portal/mineral-list-management", "bi-gem")
        ]),
        Group("studies", "الدراسات والأبحاث", "Studies & research", "bi-journal-bookmark", [AuthRoles.Admin, AuthRoles.DataEntry],
        [
            Child("studies-header", "مقدمة الصفحة", "Page introduction", $"/portal/page-header-management/{PortalStaticIds.Pages.StudiesAndResearch}", "bi-card-heading"),
            Child("studies-list", "الدراسات", "Studies", "/portal/studies-list", "bi-journal-text"),
            Child("categories", "انواع الدراسات", "Study types", "/portal/category-list", "bi-tags")
        ]),
        Group("companies", "قطاع الأعمال والشركات", "Business sector & companies", "bi-briefcase", [AuthRoles.Admin, AuthRoles.DataEntry],
        [
            Child("business-header", "مقدمة الصفحة", "Page introduction", $"/portal/page-header-management/{PortalStaticIds.BusinessSectorPageHeader}", "bi-card-heading"),
            Child("company-list", "الشركات المسجلة", "Registered companies", "/portal/company-profiles-list", "bi-buildings"),
            Child("investments", "الفرص الإستثمارية الواعدة", "Promising investment opportunities", "/portal/investment-opportunities-list", "bi-cash-coin")
        ]),
        Nav("inquiries", "الاستفسارات", "Inquiries", "/portal/inquiriesList", "bi-chat-square-text", [AuthRoles.Admin, AuthRoles.DataEntry]),
        Nav("accounts", "الحسابات", "Accounts", "/portal/account-management", "fa-solid fa-user", [AuthRoles.Admin, AuthRoles.AccountManager])
    ];

    public IReadOnlyList<PortalNavItem> GetMenuItems(bool isRtl) => Menu;

    public IReadOnlyList<PortalNavItem> GetFlatMenuItems(bool isRtl) =>
        Menu.SelectMany(Flatten).ToList();

    public bool IsActive(string href, string currentPath)
    {
        if (string.IsNullOrEmpty(href)) return false;
        return MatchesPath(href, currentPath);
    }

    public bool IsGroupActive(PortalNavItem item, string currentPath) =>
        item.Children.Any(child => IsActive(child.Href, currentPath));

    private static bool MatchesPath(string href, string currentPath)
    {
        if (currentPath.Equals(href, StringComparison.OrdinalIgnoreCase))
            return true;

        if (href.Equals("/portal/dashboard", StringComparison.OrdinalIgnoreCase)
            || href.Equals("/portal", StringComparison.OrdinalIgnoreCase))
            return false;

        return currentPath.StartsWith(href.TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase);
    }

    private static IEnumerable<PortalNavItem> Flatten(PortalNavItem item)
    {
        if (item.Children.Count > 0)
            return item.Children;

        return [item];
    }

    private static PortalNavItem Nav(string id, string ar, string en, string href, string icon, string[] roles) =>
        new()
        {
            Id = id,
            LabelAr = ar,
            LabelEn = en,
            Href = href,
            Icon = icon,
            IsEnabled = true,
            Roles = roles
        };

    private static PortalNavItem Group(string id, string ar, string en, string icon, string[] roles, PortalNavItem[] children) =>
        new()
        {
            Id = id,
            LabelAr = ar,
            LabelEn = en,
            Href = "",
            Icon = icon,
            IsEnabled = true,
            Roles = roles,
            Children = children
        };

    private static PortalNavItem Child(string id, string ar, string en, string href, string icon = "bi-arrow-left-short") =>
        new()
        {
            Id = id,
            LabelAr = ar,
            LabelEn = en,
            Href = href,
            Icon = icon,
            IsEnabled = true
        };
}
