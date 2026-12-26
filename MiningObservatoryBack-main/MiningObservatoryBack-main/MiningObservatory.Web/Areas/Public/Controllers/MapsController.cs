using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Services;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Areas.Public.Controllers;

/// <summary>Lightweight JSON endpoints for map markers (keeps HTML SSR fast).</summary>
[Area("Public")]
public class MapsController : PublicControllerBase
{
    private readonly IPublicContentLoader _content;
    private readonly IMemoryCache _cache;

    public MapsController(
        IOptions<AppSettings> appSettings,
        IPublicContentLoader content,
        IMemoryCache cache)
        : base(appSettings)
    {
        _content = content;
        _cache = cache;
    }

    [HttpGet]
    [ResponseCache(Duration = 60, VaryByQueryKeys = new[] { "culture", "ui-culture" }, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Markers(CancellationToken cancellationToken)
    {
        var culture = IsRtl ? "ar" : "en";
        var key = $"pub:map-markers:{culture}";
        var markers = await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            return await _content.LoadFacilityMapMarkersAsync(ApiBaseUrl, IsRtl, cancellationToken);
        });

        return Json(markers ?? Array.Empty<FacilityMapMarkerViewModel>());
    }
}
