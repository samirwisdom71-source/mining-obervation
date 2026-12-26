using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class BusinessController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public BusinessController(IOptions<AppSettings> appSettings, IPublicContentLoader content) : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = IsRtl ? "قطاع الأعمال" : "Business sector";
        ViewData["ActiveNav"] = "Business";

        var model = await _content.LoadBusinessIndexAsync(ApiBaseUrl, 1, 10, IsRtl, cancellationToken);
        return View(model);
    }

    public async Task<IActionResult> Companies(int page = 1, int pageSize = 12, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = IsRtl ? "جميع الشركات" : "All companies";
        ViewData["ActiveNav"] = "Business";

        var companies = await _content.LoadApprovedCompaniesAsync(ApiBaseUrl, page, pageSize, cancellationToken);
        // Labels localized inside loader via CurrentUICulture / Accept-Language
        return View(companies);
    }

    public async Task<IActionResult> Company(string id, CancellationToken cancellationToken = default)
    {
        var model = await _content.LoadCompanyProfileAsync(ApiBaseUrl, id, IsRtl, cancellationToken);
        if (model is null)
            return NotFound();

        ViewData["Title"] = model.Hero.Title;
        ViewData["ActiveNav"] = "Business";
        return View(model);
    }
}
