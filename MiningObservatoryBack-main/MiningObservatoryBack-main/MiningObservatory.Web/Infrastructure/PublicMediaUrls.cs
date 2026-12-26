namespace MiningObservatory.Web.Infrastructure;

public static class PublicMediaUrls
{
    public static string ApiAsset(string apiBaseUrl, string path, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;
        var baseUrl = apiBaseUrl.TrimEnd('/');
        return $"{baseUrl}/api/{path}?imageName={Uri.EscapeDataString(fileName)}";
    }

    public static string StudyImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/studies", fileName);

    public static string NewsImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/news", fileName);

    public static string MineralImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/minerals", fileName);

    public static string CompanyImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/company", fileName);

    public static string MiningMapImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/maps", fileName);

    public static string InvestmentImage(string apiBaseUrl, string? fileName) =>
        ApiAsset(apiBaseUrl, "Static/investmentOpportunities", fileName);

    public static string AttachmentDownload(string apiBaseUrl, string? fileName, bool inline = false)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;
        var baseUrl = apiBaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/api/Static/attachments/download?fileName={Uri.EscapeDataString(fileName)}";
        return inline ? url + "&inline=true" : url;
    }

    public static string HeroVideo(string apiBaseUrl) =>
        string.IsNullOrWhiteSpace(apiBaseUrl)
            ? string.Empty
            : $"{apiBaseUrl.TrimEnd('/')}/api/Static/DownloadHeroSectionVid";

    public static string UserProfileImage(string apiBaseUrl, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;
        var trimmed = fileName.Trim();
        return ApiAsset(apiBaseUrl, "Static/user-profile", trimmed);
    }

    public static string UserProfileImageLocal(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;
        return $"/uploads/user/{Uri.EscapeDataString(fileName.Trim())}";
    }
}
