namespace MiningObservatory.Web.ViewModels.Public;

/// <summary>
/// Neutral fallbacks when CMS data is empty. These must never fabricate business data
/// (mineral names, metrics, mining areas) — sections simply collapse when no
/// approved content exists.
/// </summary>
public static class MineralsPageFallbacks
{
    public static PageHeaderViewModel PageHeader(bool isRtl) => new()
    {
        Title = isRtl ? "بيانات المعادن" : "Minerals data",
        Content = isRtl
            ? "استكشف المواد الخام والصناعية ومناطق التعدين في إمارة الفجيرة."
            : "Explore raw and industrial materials and mining areas in Fujairah."
    };

    /// <summary>Empty section shell: no invented metric values and no decorative chart.</summary>
    public static SectionMetricsViewModel RawMaterials(bool isRtl) => new()
    {
        Title = isRtl ? "المواد الخام" : "Raw materials",
        ShowChartPanel = false,
        Cards = []
    };

    public static void EnsureCarousel(MaterialsCarouselViewModel model, bool isRtl)
    {
        if (model.HasItems)
            return;

        // Provide labels only; no fabricated mineral items. The carousel partial
        // hides itself when there are no items.
        model.SectionTitle = isRtl
            ? "المواد الخام والصناعية في الفجيرة"
            : "Raw and industrial materials in Fujairah";
        model.ShowMoreLabel = isRtl ? "عرض المزيد" : "Show more";
        model.ShowMoreUrl = "/Public/Minerals/All";
    }

    public static void EnsureMiningMaps(MiningMapsSectionViewModel model, bool isRtl)
    {
        if (model.HasItems)
            return;

        // Label only; no fabricated mining areas. The section hides when empty.
        model.SectionTitle = isRtl ? "مناطق التعدين" : "Mining areas";
    }
}
