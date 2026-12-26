using Microsoft.AspNetCore.Localization;

namespace MiningObservatory.Web.Infrastructure.Qa;

public sealed class CultureCheckItem
{
    public string Code { get; init; } = "";
    public string Direction { get; init; } = "";
    public string SamplePublicUrl { get; init; } = "";
}

public sealed class LocalizationVerificationReport
{
    public IReadOnlyList<CultureCheckItem> SupportedCultures { get; init; } = [];
    public string DefaultCulture { get; init; } = "ar";
    public string CookieName { get; init; } = ".AspNetCore.Culture";
    public string QueryKey { get; init; } = "culture";
}

public interface ILocalizationVerificationService
{
    LocalizationVerificationReport BuildReport();
}

public sealed class LocalizationVerificationService : ILocalizationVerificationService
{
    public LocalizationVerificationReport BuildReport() => new()
    {
        DefaultCulture = "ar",
        CookieName = CookieRequestCultureProvider.DefaultCookieName,
        QueryKey = "culture",
        SupportedCultures =
        [
            new() { Code = "ar", Direction = "rtl", SamplePublicUrl = "/?culture=ar" },
            new() { Code = "en", Direction = "ltr", SamplePublicUrl = "/?culture=en" }
        ]
    };
}
