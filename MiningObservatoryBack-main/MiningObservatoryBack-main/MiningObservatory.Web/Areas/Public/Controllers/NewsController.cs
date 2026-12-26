using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;

namespace MiningObservatory.Web.Areas.Public.Controllers;

public class NewsController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;

    public NewsController(IOptions<AppSettings> appSettings, IPublicContentLoader content) : base(appSettings)
    {
        _content = content;
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var model = await _content.LoadNewsDetailsAsync(ApiBaseUrl, id, cancellationToken);
        if (model is null)
            return NotFound();

        ViewData["Title"] = model.Hero.Title;
        ViewData["ActiveNav"] = "Home";
        return View(model);
    }
}
