using Microsoft.AspNetCore.Mvc;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public abstract class PlaceholderPageController : Controller
{
    protected IActionResult PlaceholderView(string title, string routeNote)
    {
        ViewData["Title"] = title;
        ViewData["RouteNote"] = routeNote;
        return View("~/Areas/Public/Views/Shared/Placeholder.cshtml");
    }
}
