using MiningObservatory.Web.Infrastructure.Middleware;

namespace MiningObservatory.Web.Infrastructure.Qa;

public sealed class RouteVerificationReport
{
    public IReadOnlyList<RouteCheckItem> PublicMvcRoutes { get; init; } = [];
    public IReadOnlyList<LegacyRedirectItem> LegacyRedirects { get; init; } = [];
    public IReadOnlyList<RouteCheckItem> PortalBlazorRoutes { get; init; } = [];
}

public sealed class RouteCheckItem
{
    public string Route { get; init; } = "";
    public string Description { get; init; } = "";
    public string Area { get; init; } = "";
}

public sealed class LegacyRedirectItem
{
    public string LegacyPath { get; init; } = "";
    public string TargetPath { get; init; } = "";
}

public interface IRouteVerificationService
{
    RouteVerificationReport BuildReport();
}

public sealed class RouteVerificationService : IRouteVerificationService
{
    public RouteVerificationReport BuildReport() => new()
    {
        PublicMvcRoutes =
        [
            new() { Route = "/", Area = "Public", Description = "Home" },
            new() { Route = "/Public/Facilities", Area = "Public", Description = "Facilities" },
            new() { Route = "/Public/Minerals", Area = "Public", Description = "Minerals index" },
            new() { Route = "/Public/Minerals/All", Area = "Public", Description = "All materials" },
            new() { Route = "/Public/Studies", Area = "Public", Description = "Studies" },
            new() { Route = "/Public/Business", Area = "Public", Description = "Business sector" },
            new() { Route = "/Public/Investment", Area = "Public", Description = "Investments" },
            new() { Route = "/Public/Search", Area = "Public", Description = "Algolia search" },
            new() { Route = "/Account/Auth/Login", Area = "Account", Description = "Login" },
            new() { Route = "/Public/Policy/Privacy", Area = "Public", Description = "Privacy policy" }
        ],
        LegacyRedirects = LegacyRouteCatalog.All.Select(x => new LegacyRedirectItem
        {
            LegacyPath = x.Legacy,
            TargetPath = x.Target
        }).ToList(),
        PortalBlazorRoutes =
        [
            new() { Route = "/portal/dashboard", Area = "Portal", Description = "Dashboard" },
            new() { Route = "/portal/heroSection", Area = "Portal", Description = "Hero video" },
            new() { Route = "/portal/about-observatory", Area = "Portal", Description = "About observatory copy" },
            new() { Route = "/portal/facility-management", Area = "Portal", Description = "Facilities CMS" },
            new() { Route = "/portal/minerals-management", Area = "Portal", Description = "Minerals CMS" },
            new() { Route = "/portal/studiesAndResearch-managemnet", Area = "Portal", Description = "Studies CMS" },
            new() { Route = "/portal/news-management", Area = "Portal", Description = "News CMS" },
            new() { Route = "/portal/company-management", Area = "Portal", Description = "Companies CMS" },
            new() { Route = "/portal/investment-opportunities-list", Area = "Portal", Description = "Investments CMS" },
            new() { Route = "/portal/inquiriesList", Area = "Portal", Description = "Inquiries" },
            new() { Route = "/portal/maps-management-list", Area = "Portal", Description = "Maps CMS" },
            new() { Route = "/portal/notifications", Area = "Portal", Description = "Notification center" },
            new() { Route = "/portal/command-search", Area = "Portal", Description = "Command search" }
        ]
    };
}

/// <summary>Canonical list for QA and redirect verification (keep in sync with LegacyRouteRedirectMiddleware).</summary>
public static class LegacyRouteCatalog
{
    public static readonly (string Legacy, string Target)[] All =
    [
        ("/login", "/Account/Auth/Login"),
        ("/facilities", "/Public/Facilities"),
        ("/minerals-data", "/Public/Minerals"),
        ("/studies-research", "/Public/Studies"),
        ("/business-sector", "/Public/Business"),
        ("/portal", "/portal/dashboard"),
        ("/company-management", "/portal/company-management"),
        ("/materials-details/{id}", "/Public/Minerals/Details/{id}"),
        ("/new-detail/{id}", "/Public/News/Details/{id}"),
        ("/company-profile/{accountId}", "/Public/Business/Company/{accountId}")
    ];
}
