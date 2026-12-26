using MiningObservatory.BLL.Helpers;
using MiningObservatory.BLL.Enums;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>
/// Resolves public media URLs with safe file-name handling, optional physical existence checks,
/// and category-specific placeholder fallbacks.
/// </summary>
public sealed class PublicMediaResolver(IWebHostEnvironment environment, IConfiguration configuration) : IPublicMediaResolver
{
    private static readonly Dictionary<PublicMediaKind, string> Placeholders = new()
    {
        [PublicMediaKind.Company] = "/images/placeholders/company.svg",
        [PublicMediaKind.Mineral] = "/images/placeholders/mineral.svg",
        [PublicMediaKind.Study] = "/images/placeholders/study.svg",
        [PublicMediaKind.News] = "/images/placeholders/news.svg",
        [PublicMediaKind.Investment] = "/images/placeholders/investment.svg",
        [PublicMediaKind.MiningMap] = "/images/placeholders/map.svg",
        [PublicMediaKind.Generic] = "/images/placeholders/generic.svg"
    };

    public string ResolveImageUrl(string apiBaseUrl, PublicMediaKind kind, string? fileName)
    {
        if (!TryNormalizeFileName(fileName, out var safeName))
            return Placeholder(kind);

        if (!PhysicalFileExists(kind, safeName))
            return Placeholder(kind);

        return kind switch
        {
            PublicMediaKind.Company => PublicMediaUrls.CompanyImage(apiBaseUrl, safeName),
            PublicMediaKind.Mineral => PublicMediaUrls.MineralImage(apiBaseUrl, safeName),
            PublicMediaKind.Study => PublicMediaUrls.StudyImage(apiBaseUrl, safeName),
            PublicMediaKind.News => PublicMediaUrls.NewsImage(apiBaseUrl, safeName),
            PublicMediaKind.Investment => PublicMediaUrls.InvestmentImage(apiBaseUrl, safeName),
            PublicMediaKind.MiningMap => PublicMediaUrls.MiningMapImage(apiBaseUrl, safeName),
            _ => PublicMediaUrls.ApiAsset(apiBaseUrl, "Static/news", safeName)
        };
    }

    public bool IsSafeFileName(string? fileName) =>
        TryNormalizeFileName(fileName, out _);

    private static string Placeholder(PublicMediaKind kind) =>
        Placeholders.TryGetValue(kind, out var path) ? path : Placeholders[PublicMediaKind.Generic];

    private static bool TryNormalizeFileName(string? fileName, out string safeName)
    {
        safeName = string.Empty;
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        var decoded = Uri.UnescapeDataString(fileName.Trim());
        if (decoded.Contains("..", StringComparison.Ordinal)
            || decoded.Contains('/', StringComparison.Ordinal)
            || decoded.Contains('\\', StringComparison.Ordinal))
            return false;

        var baseName = Path.GetFileName(decoded);
        if (string.IsNullOrWhiteSpace(baseName))
            return false;

        safeName = baseName;
        return true;
    }

    private bool PhysicalFileExists(PublicMediaKind kind, string fileName)
    {
        var relativeFolder = kind switch
        {
            PublicMediaKind.Company => HelperFile.GetFolderPath(UploadFolder.company),
            PublicMediaKind.Mineral => HelperFile.GetFolderPath(UploadFolder.minerals),
            PublicMediaKind.Study => HelperFile.GetFolderPath(UploadFolder.study),
            PublicMediaKind.News => HelperFile.GetFolderPath(UploadFolder.news),
            PublicMediaKind.Investment => HelperFile.GetFolderPath(UploadFolder.investmentOpportunities),
            PublicMediaKind.MiningMap => HelperFile.GetFolderPath(UploadFolder.Maps),
            _ => "uploads/news"
        };

        foreach (var root in ResolveStorageRoots())
        {
            var fullPath = Path.GetFullPath(Path.Combine(root, relativeFolder, fileName));
            var rootFull = Path.GetFullPath(root);
            if (!fullPath.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
                continue;

            if (File.Exists(fullPath))
                return true;
        }

        return false;
    }

    private IEnumerable<string> ResolveStorageRoots()
    {
        yield return environment.WebRootPath;

        var configured = configuration["MediaStorage:PhysicalRoot"];
        if (!string.IsNullOrWhiteSpace(configured))
            yield return Path.GetFullPath(configured);

        var contentRoot = environment.ContentRootPath;
        yield return Path.GetFullPath(Path.Combine(contentRoot, "..", "MiningObservatory.API", "wwwroot"));
        yield return Path.GetFullPath(Path.Combine(contentRoot, "..", "..", "MiningObservatory.API", "wwwroot"));
    }
}
