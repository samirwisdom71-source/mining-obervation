using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;

namespace MiningObservatory.Web.Services.Portal;

/// <summary>Mirrors API StaticController hero video upload (wwwroot/uploads/HeroSection).</summary>
public sealed class PortalHeroVideoService : IPortalHeroVideoService
{
    private const long MaxBytes = 20 * 1024 * 1024;
    private static readonly string[] AllowedTypes = ["video/mp4", "video/webm", "video/avi", "video/x-matroska"];

    private readonly IWebHostEnvironment _env;
    private readonly ILogger<PortalHeroVideoService> _logger;

    public PortalHeroVideoService(IWebHostEnvironment env, ILogger<PortalHeroVideoService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public string GetStreamUrl(string apiBaseUrl) =>
        $"{apiBaseUrl.TrimEnd('/')}/api/Static/DownloadHeroSectionVid?t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

    public async Task<(bool Success, string? Error)> UploadAsync(IBrowserFile file, CancellationToken cancellationToken = default)
    {
        if (file.Size == 0)
            return (false, "Empty file");

        if (file.Size > MaxBytes)
            return (false, "File exceeds 20 MB");

        if (!AllowedTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            return (false, "Invalid video type");

        var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "HeroSection");
        Directory.CreateDirectory(folder);

        var ext = Path.GetExtension(file.Name);
        if (string.IsNullOrEmpty(ext))
            ext = ".mp4";

        var fileName = "HeroSectionVid" + ext;
        var filePath = Path.Combine(folder, fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);

        await using var readStream = file.OpenReadStream(MaxBytes, cancellationToken);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await readStream.CopyToAsync(stream, cancellationToken);

        _logger.LogInformation("Hero video saved to {Path}", filePath);
        return (true, null);
    }
}
