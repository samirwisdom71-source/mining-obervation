using System.Globalization;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>
/// Centralized bilingual field selection for public pages.
/// </summary>
public static class PublicLocalizedText
{
    public static bool IsArabic =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            .Equals("ar", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Picks the field for the active UI culture. When the primary field is empty,
    /// optionally falls back to the other language (explicit policy — not silent mixing in cards).
    /// </summary>
    public static string Pick(bool isRtl, string? ar, string? en, bool allowCrossLanguageFallback = true)
    {
        var primary = isRtl ? ar : en;
        var secondary = isRtl ? en : ar;

        if (!string.IsNullOrWhiteSpace(primary))
            return primary.Trim();

        if (allowCrossLanguageFallback && !string.IsNullOrWhiteSpace(secondary))
            return secondary.Trim();

        return string.Empty;
    }

    public static string? PickNullable(bool isRtl, string? ar, string? en, bool allowCrossLanguageFallback = true)
    {
        var value = Pick(isRtl, ar, en, allowCrossLanguageFallback);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
