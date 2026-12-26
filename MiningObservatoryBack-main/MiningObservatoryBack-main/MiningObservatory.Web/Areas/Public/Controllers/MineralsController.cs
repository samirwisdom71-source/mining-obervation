using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class MineralsController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public MineralsController(IOptions<AppSettings> appSettings, IPublicContentLoader content)
        : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = IsRtl ? "بيانات المواد" : "Materials Data";
        ViewData["ActiveNav"] = "Minerals";

        var pageHeader = await _content.LoadPageHeaderAsync(PublicStaticIds.Pages.MineralsManagement, cancellationToken);
        var rawMaterials = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.RawMaterialsId, cancellationToken);
        var mineralsSectionTwo = await _content.LoadSectionMetricsAsync(PublicStaticIds.Sections.MineralsSectionTwo, cancellationToken);
        var mineralsCarousel = await _content.LoadMineralsCarouselAsync(ApiBaseUrl, 1, 12, IsRtl, cancellationToken);
        var miningMaps = await _content.LoadMiningMapsAsync(ApiBaseUrl, IsRtl, cancellationToken);

        var model = new MineralsIndexViewModel
        {
            IsRtl = IsRtl,
            PageHeader = pageHeader ?? MineralsPageFallbacks.PageHeader(IsRtl),
            RawMaterials = rawMaterials ?? MineralsPageFallbacks.RawMaterials(IsRtl),
            MineralsSectionTwo = mineralsSectionTwo,
            MineralsCarousel = mineralsCarousel,
            MiningMaps = miningMaps
        };

        MineralsPageFallbacks.EnsureCarousel(model.MineralsCarousel, IsRtl);
        MineralsPageFallbacks.EnsureMiningMaps(model.MiningMaps, IsRtl);

        return View(model);
    }

    public async Task<IActionResult> All(int page = 1, int pageSize = 12, string? q = null, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = IsRtl ? "جميع المواد" : "All materials";
        ViewData["ActiveNav"] = "Minerals";

        var model = await _content.LoadMaterialListAsync(ApiBaseUrl, page, pageSize, IsRtl, cancellationToken);
        if (!string.IsNullOrWhiteSpace(q))
        {
            model.Items.Items = model.Items.Items
                .Where(m => m.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var model = await _content.LoadMaterialDetailsAsync(ApiBaseUrl, id, cancellationToken);
        if (model is null)
            return NotFound();

        // Direction must follow the request culture, not the view model default.
        model.IsRtl = IsRtl;
        ViewData["Title"] = model.Hero.Title;
        ViewData["ActiveNav"] = "Minerals";
        return View(model);
    }
}
