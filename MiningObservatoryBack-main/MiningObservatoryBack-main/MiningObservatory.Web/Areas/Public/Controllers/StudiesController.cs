using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class StudiesController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public StudiesController(IOptions<AppSettings> appSettings, IPublicContentLoader content) : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 8, string? q = null, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = IsRtl ? "الدراسات والبحوث" : "Studies & research";
        ViewData["ActiveNav"] = "Studies";

        var model = await _content.LoadStudyListAsync(ApiBaseUrl, page, pageSize, IsRtl, cancellationToken);
        model.SearchQuery = q;
        if (!string.IsNullOrWhiteSpace(q))
        {
            model.Studies.Items = model.Studies.Items
                .Where(s => s.Title.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var model = await _content.LoadStudyDetailsAsync(ApiBaseUrl, id, IsRtl, cancellationToken);
        if (model is null)
            return NotFound();

        ViewData["Title"] = model.Hero.Title;
        ViewData["ActiveNav"] = "Studies";
        return View(model);
    }
}
