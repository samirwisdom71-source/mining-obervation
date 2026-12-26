using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Models;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class HomeController : PublicControllerBase
{
    private readonly IPublicPageComposer _composer;
    private readonly IHostEnvironment _env;

    public HomeController(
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
        ViewData["Title"] = IsRtl ? "الرئيسية" : "Home";
        ViewData["ActiveNav"] = "Home";
        ViewData["CanonicalUrl"] = Url.Action(nameof(Index), "Home", new { area = "Public" }, Request.Scheme);
        ViewData["MetaDescription"] = IsRtl
            ? "مرصد الفجيرة التعديني — بيانات القطاع والمرافق والدراسات."
            : "Fujairah Mining Observatory — sector data, facilities, and studies.";

        var (model, timings) = await _composer.ComposeHomeAsync(
            ApiBaseUrl,
            IsRtl,
            HttpContext.RequestServices.GetRequiredService<IConfiguration>(),
            cancellationToken);

        var siteContent = HttpContext.RequestServices.GetRequiredService<ISiteContentService>();
        var research = await siteContent.GetHomeResearchCopyAsync(IsRtl, cancellationToken);
        model.ResearchHeading = research.Heading;
        model.ResearchLead = research.Lead;

        if (_env.IsDevelopment())
        {
            Response.Headers["X-Fmo-Home-Load-Ms"] = timings.FirstOrDefault(t => t.Name == "home-total")?.ElapsedMs.ToString() ?? "";
            Response.Headers["X-Fmo-Timings"] = string.Join("|", timings.Select(t => $"{t.Name}:{t.ElapsedMs}"));
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
