namespace MiningObservatory.Web.Infrastructure.Middleware;

/// <summary>301 redirects from legacy Angular/React paths to MVC routes for safe cutover.</summary>
public sealed class LegacyRouteRedirectMiddleware
{
    private static readonly Dictionary<string, string> ExactRedirects = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/login"] = "/Account/Auth/Login",
        ["/forgot-password"] = "/Account/Auth/ForgotPassword",
        ["/reset-password"] = "/Account/Auth/ResetPassword",
        ["/confirm-email"] = "/Account/Auth/ConfirmEmail",
        ["/facilities"] = "/Public/Facilities",
        ["/minerals-data"] = "/Public/Minerals",
        ["/all-materials"] = "/Public/Minerals/All",
        ["/studies-research"] = "/Public/Studies",
        ["/business-sector"] = "/Public/Business",
        ["/all-company-profile"] = "/Public/Business/Companies",
        ["/all-investment-opportunities"] = "/Public/Investment",
        ["/staff-profile"] = "/Account/Profile",
        ["/privacy"] = "/Public/Policy/Privacy",
        ["/open-data-policy"] = "/Public/Policy/OpenData",
        ["/sharing-data-policy"] = "/Public/Policy/SharingData",
        ["/portal"] = "/portal/dashboard",
        ["/dashboard"] = "/portal/dashboard",
        ["/heroSection"] = "/portal/heroSection",
        ["/company-management"] = "/portal/company-management",
        ["/investment-opportunities-list"] = "/portal/investment-opportunities-list",
        ["/inquiriesList"] = "/portal/inquiriesList",
        ["/maps-management-list"] = "/portal/maps-management-list",
        ["/minerals-management"] = "/portal/minerals-management",
        ["/news-management"] = "/portal/news-management",
        ["/studiesAndResearch-managemnet"] = "/portal/studiesAndResearch-managemnet",
        ["/facility-management"] = "/portal/facility-management",
        ["/Account/Management"] = "/portal/account-management",
        ["/account-management"] = "/portal/account-management"
    };

    private readonly RequestDelegate _next;

    public LegacyRouteRedirectMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        if (ExactRedirects.TryGetValue(path, out var target))
        {
            context.Response.Redirect(target, permanent: false);
            return;
        }

        if (path.StartsWith("/materials-details/", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(path["/materials-details/".Length..], out var mineralId))
        {
            context.Response.Redirect($"/Public/Minerals/Details/{mineralId}");
            return;
        }

        if (path.StartsWith("/new-detail/", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(path["/new-detail/".Length..], out var newsId))
        {
            context.Response.Redirect($"/Public/News/Details/{newsId}");
            return;
        }

        if (path.StartsWith("/investment-opportunities-details/", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(path["/investment-opportunities-details/".Length..], out var invId))
        {
            context.Response.Redirect($"/Public/Investment/Details/{invId}");
            return;
        }

        if (path.StartsWith("/company-profile/", StringComparison.OrdinalIgnoreCase))
        {
            var accountId = path["/company-profile/".Length..];
            context.Response.Redirect($"/Public/Business/Company/{accountId}");
            return;
        }

        if (path.StartsWith("/studies-research/", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith("/details/", StringComparison.OrdinalIgnoreCase) == false)
        {
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 4 && segments[^2] == "details" && int.TryParse(segments[^1], out var studyId))
                context.Response.Redirect($"/Public/Studies/Details/{studyId}");
            return;
        }

        await _next(context);
    }
}
