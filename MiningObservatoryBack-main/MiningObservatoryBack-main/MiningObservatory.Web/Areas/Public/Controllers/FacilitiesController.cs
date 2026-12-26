using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class FacilitiesController : PublicControllerBase
{
    private readonly IPublicPageComposer _composer;
    private readonly IHostEnvironment _env;

    public FacilitiesController(
        IOptions<AppSettings> appSettings,
        IPublicPageComposer composer,
        IHostEnvironment env)
        : base(appSettings)
    {
        _composer = composer;
        _env = env;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = IsRtl ? "بيانات المنشآت" : "Facilities Data";
        ViewData["ActiveNav"] = "Facilities";
        ViewData["BodyClass"] = "public-facilities";

        var (model, timings) = await _composer.ComposeFacilitiesAsync(ApiBaseUrl, IsRtl, cancellationToken);

        if (_env.IsDevelopment())
        {
            Response.Headers["X-Fmo-Facilities-Load-Ms"] = timings.FirstOrDefault(t => t.Name == "facilities-total")?.ElapsedMs.ToString() ?? "";
            Response.Headers["X-Fmo-Timings"] = string.Join("|", timings.Select(t => $"{t.Name}:{t.ElapsedMs}"));
        }

        return View(model);
    }
}
