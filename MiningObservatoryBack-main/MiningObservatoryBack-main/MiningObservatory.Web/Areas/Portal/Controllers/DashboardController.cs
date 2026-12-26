using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Areas.Portal.Controllers;

/// <summary>MVC entry for portal; Blazor dashboard lives at /portal/dashboard.</summary>
[Area("Portal")]
[Authorize(Policy = AuthPolicies.PortalAccess)]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return Redirect("/portal/dashboard");
    }
}
