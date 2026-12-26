using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Models;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class HomeController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public HomeController(IOptions<AppSettings> appSettings, IPublicContentLoader content)
        : base(appSettings)
    {
        _content = content;
    }

    [ResponseCache(Duration = 120, VaryByHeader = "Accept-Language")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = IsRtl ? "الرئيسية" : "Home";
        ViewData["ActiveNav"] = "Home";
        ViewData["CanonicalUrl"] = Url.Action(nameof(Index), "Home", new { area = "Public" }, Request.Scheme);
        ViewData["MetaDescription"] = IsRtl
            ? "مرصد الفجيرة التعديني — بيانات القطاع والمرافق والدراسات."
            : "Fujairah Mining Observatory — sector data, facilities, and studies.";

        var workforceNumbers = await _content.LoadNumbersSectionAsync(PublicStaticIds.Sections.MiningSectorWorkforceHomeSectionId, cancellationToken);
        var miningFacilitiesPreview = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.MiningFacilitySection, cancellationToken);
        var logisticsCompanies = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.LogisticsCompaniesSectionId, cancellationToken);
        var latestNews = await _content.LoadLatestNewsAsync(ApiBaseUrl, IsRtl, cancellationToken);
        var miningMaps = await _content.LoadMiningMapsAsync(ApiBaseUrl, IsRtl, cancellationToken);

        var model = new HomeIndexViewModel
        {
            ApiBaseUrl = ApiBaseUrl,
            IsRtl = IsRtl,
            WorkforceNumbers = workforceNumbers,
            MiningFacilitiesPreview = miningFacilitiesPreview,
            LogisticsCompanies = logisticsCompanies,
            LatestNews = latestNews,
            MiningMaps = miningMaps,
            Search = _content.BuildSearchScaffold(IsRtl, HttpContext.RequestServices.GetRequiredService<IConfiguration>())
        };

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
