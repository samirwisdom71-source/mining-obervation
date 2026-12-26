namespace MiningObservatory.Web.ViewModels.Public;

/// <summary>Visual fallbacks when API data is empty — keeps minerals page height aligned with Angular.</summary>
public static class MineralsPageFallbacks
{
    public static PageHeaderViewModel PageHeader(bool isRtl) => new()
    {
        Title = isRtl ? "بيانات المعادن" : "Minerals data",
        Content = isRtl
            ? "استكشف المواد الخام والصناعية ومناطق التعدين في إمارة الفجيرة."
            : "Explore raw and industrial materials and mining areas in Fujairah."
    };

    public static SectionMetricsViewModel RawMaterials(bool isRtl) => new()
    {
        Title = isRtl ? "المواد الخام" : "Raw materials",
        Description = isRtl
            ? "مؤشرات رئيسية عن المواد الخام والقطاع التعديني في الإمارة."
            : "Key indicators for raw materials and the mining sector in the emirate.",
        ShowChartPanel = true,
        Cards =
        [
            new MetricCardViewModel { MainTitle = isRtl ? "أنواع المواد" : "Material types", Value = 24, Subtitle = isRtl ? "مادة" : "types" },
            new MetricCardViewModel { MainTitle = isRtl ? "الإنتاج السنوي" : "Annual output", Value = 1200, Subtitle = isRtl ? "ألف طن" : "k tons" },
            new MetricCardViewModel { MainTitle = isRtl ? "المنشآت" : "Facilities", Value = 48, Subtitle = isRtl ? "منشأة" : "sites" }
        ]
    };

    public static void EnsureCarousel(MaterialsCarouselViewModel model, bool isRtl)
    {
        if (model.HasItems)
            return;

        model.SectionTitle = isRtl
            ? "المواد الخام والصناعية في الفجيرة"
            : "Raw and industrial materials in Fujairah";
        model.ShowMoreLabel = isRtl ? "عرض المزيد" : "Show more";
        model.ShowMoreUrl = "/Public/Minerals/All";

        var names = isRtl
            ? new[] { "الجبس", "النحاس", "الكلس", "الرخام", "الحديد", "البوكسايت" }
            : new[] { "Gypsum", "Copper", "Limestone", "Marble", "Iron", "Bauxite" };

        model.Items = names.Select((name, i) => new MaterialCardViewModel
        {
            Id = i + 1,
            Name = name,
            ImageSrc = $"/images/MiningArea{(i % 3) + 1}.jpg"
        }).ToList();
    }

    public static void EnsureMiningMaps(MiningMapsSectionViewModel model, bool isRtl)
    {
        if (model.HasItems)
            return;

        model.SectionTitle = isRtl ? "مناطق التعدين" : "Mining areas";
        var titles = isRtl
            ? new[] { "منطقة التعدين الشمالية", "منطقة الوادي", "منطقة الساحل" }
            : new[] { "North mining zone", "Wadi district", "Coastal zone" };
        var subs = isRtl
            ? new[] { "مواد خام", "تشغيل نشط", "لوجستيات" }
            : new[] { "Raw materials", "Active operations", "Logistics" };

        model.Items = titles.Select((title, i) => new MiningMapItemViewModel
        {
            Id = i + 1,
            Title = title,
            SubTitle = subs[i],
            ImageSrc = $"/images/MiningArea{(i % 3) + 1}.jpg"
        }).ToList();
    }
}
