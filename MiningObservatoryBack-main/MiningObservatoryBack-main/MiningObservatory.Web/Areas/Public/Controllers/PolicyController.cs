using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;

namespace MiningObservatory.Web.Areas.Public.Controllers;

[Area("Public")]
public class PolicyController : PublicControllerBase
{
    public PolicyController(IOptions<AppSettings> appSettings) : base(appSettings)
    {
    }

    public IActionResult Privacy()
    {
        ViewData["ActiveNav"] = "";
        return View();
    }

    public IActionResult OpenData()
    {
        ViewData["ActiveNav"] = "";
        return View();
    }

    public IActionResult SharingData()
    {
        ViewData["ActiveNav"] = "";
        return View();
    }
}
