using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class FacilitiesController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public FacilitiesController(IOptions<AppSettings> appSettings, IPublicContentLoader content)
        : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = IsRtl ? "بيانات المنشآت" : "Facilities";
        ViewData["ActiveNav"] = "Facilities";
        ViewData["BodyClass"] = "public-facilities";

        // Sequential loads — shared scoped DbContext cannot run parallel queries (Task.WhenAll caused empty page).
        var pageHeader = await _content.LoadPageHeaderAsync(PublicStaticIds.Pages.FacilityManagement, cancellationToken);
        var miningFacility = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.MiningFacilitySection, cancellationToken);
        var activity = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.MiningfacilitiesByActivityId, cancellationToken);
        var workforce = await _content.LoadNumbersSectionAsync(PublicStaticIds.Sections.MiningSectorWorkforceSectionId, cancellationToken);
        var mapMarkers = await _content.LoadFacilityMapMarkersAsync(ApiBaseUrl, cancellationToken);

        var model = new FacilitiesIndexViewModel
        {
            IsRtl = IsRtl,
            ApiBaseUrl = ApiBaseUrl,
            PageHeader = pageHeader ?? new PageHeaderViewModel(),
            MiningFacilityData = miningFacility,
            MiningfacilitiesByActivity = activity,
            WorkforceNumbers = workforce,
            MapMarkers = mapMarkers
        };

        return View(model);
    }
}
