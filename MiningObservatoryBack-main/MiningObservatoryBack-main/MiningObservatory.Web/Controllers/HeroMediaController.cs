using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;

namespace MiningObservatory.Web.Controllers;

/// <summary>Serves hero video on the same origin as the public site (avoids CORS blocking &lt;video&gt;).</summary>
[Route("media")]
public class HeroMediaController : Controller
{
    private const string HeroFileName = "HeroSectionVid.mp4";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IWebHostEnvironment _environment;
    private readonly string _apiBase;

    public HeroMediaController(
        IHttpClientFactory httpClientFactory,
        IWebHostEnvironment environment,
        IOptions<AppSettings> appSettings)
    {
        _httpClientFactory = httpClientFactory;
        _environment = environment;
        _apiBase = appSettings.Value.ApiUrl?.TrimEnd('/') ?? string.Empty;
    }

    [HttpGet("hero-video")]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> HeroVideo(CancellationToken cancellationToken)
    {
        foreach (var path in ResolveLocalVideoPaths())
        {
            if (!System.IO.File.Exists(path))
                continue;

            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(stream, "video/mp4", enableRangeProcessing: true);
        }

        if (string.IsNullOrWhiteSpace(_apiBase))
            return NotFound();

        var url = $"{_apiBase}/api/Static/DownloadHeroSectionVid";
        var client = _httpClientFactory.CreateClient(nameof(HeroMediaController));
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var contentType = response.Content.Headers.ContentType?.MediaType ?? "video/mp4";
        var remoteStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return File(remoteStream, contentType, enableRangeProcessing: true);
    }

    private IEnumerable<string> ResolveLocalVideoPaths()
    {
        yield return Path.Combine(_environment.WebRootPath, "uploads", "HeroSection", HeroFileName);

        var contentRoot = _environment.ContentRootPath;
        yield return Path.GetFullPath(Path.Combine(contentRoot, "..", "MiningObservatory.API", "wwwroot", "uploads", "HeroSection", HeroFileName));
        yield return Path.GetFullPath(Path.Combine(contentRoot, "..", "..", "MiningObservatory.API", "wwwroot", "uploads", "HeroSection", HeroFileName));
    }
}
