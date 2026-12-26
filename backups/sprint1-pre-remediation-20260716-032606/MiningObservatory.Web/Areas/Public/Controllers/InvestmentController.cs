using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class InvestmentController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public InvestmentController(IOptions<AppSettings> appSettings, IPublicContentLoader content) : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 12, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = IsRtl ? "فرص الاستثمار" : "Investment opportunities";
        ViewData["ActiveNav"] = "Investment";

        var model = await _content.LoadInvestmentListAsync(ApiBaseUrl, page, pageSize, IsRtl, cancellationToken);
        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var model = await _content.LoadInvestmentDetailsAsync(ApiBaseUrl, id, IsRtl, cancellationToken);
        if (model is null)
            return NotFound();

        ViewData["Title"] = model.Hero.Title;
        ViewData["ActiveNav"] = "Investment";
        return View(model);
    }
}
