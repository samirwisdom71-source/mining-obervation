using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.Services.Search;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

[Area("Public")]
public sealed class SearchController : PublicControllerBase
{
    private readonly IAlgoliaSearchService _search;

    public SearchController(IOptions<AppSettings> appSettings, IAlgoliaSearchService search)
        : base(appSettings)
    {
        _search = search;
    }

    [HttpGet]
    // SRCH-01: do not cache Search HTML — ResponseCache VaryByQueryKeys cannot include culture cookie,
    // so AR/EN pages would share one entry when only q varies (language switcher uses cookies).
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken)
    {
        ViewData["Title"] = IsRtl ? "نتائج البحث" : "Search results";
        ViewData["ActiveNav"] = "Home";
        ViewData["CanonicalUrl"] = Url.Action(nameof(Index), "Search", new { area = "Public", q }, Request.Scheme);

        var hits = string.IsNullOrWhiteSpace(q)
            ? Array.Empty<AlgoliaHitViewModel>()
            : await _search.SearchAsync(q, 24, cancellationToken);

        return View(new SearchResultsViewModel
        {
            IsRtl = IsRtl,
            Query = q ?? "",
            Hits = hits,
            AlgoliaConfigured = _search.IsConfigured
        });
    }

    [HttpGet]
    public async Task<IActionResult> Suggest(string q, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(q) || !_search.IsConfigured)
            return Json(Array.Empty<object>());

        var hits = await _search.SearchAsync(q, 6, cancellationToken);
        return Json(hits.Select(h => new
        {
            title = IsRtl ? h.Title : (h.TitleEn ?? h.Title),
            url = h.Route,
            type = h.TypeLabel
        }));
    }
}
