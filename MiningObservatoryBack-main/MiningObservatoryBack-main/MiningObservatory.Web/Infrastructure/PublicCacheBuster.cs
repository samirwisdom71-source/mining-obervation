using MiningObservatory.BLL.Interfaces;
using MiningObservatory.Web.Infrastructure.Caching;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>Clears public-site cache keys after portal CMS saves.</summary>
public static class PublicCacheBuster
{
    private static readonly string[] Cultures = ["ar", "en"];

    public static void BustSection(ICacheService cache, string staticId)
    {
        cache.Remove(WebCacheKeys.Section(staticId));
        foreach (var culture in Cultures)
        {
            cache.Remove($"pub:section:{staticId}:{culture}");
            cache.Remove($"pub:section-cards:{staticId}:{culture}");
            cache.Remove($"pub:numbers:{staticId}:{culture}");
        }
    }

    public static void BustPageHeader(ICacheService cache, string pageId)
    {
        cache.Remove(WebCacheKeys.PageHeader(pageId));
        foreach (var culture in Cultures)
            cache.Remove($"pub:header:{pageId}:{culture}");
    }

    public static void BustBusinessIndex(ICacheService cache)
    {
        foreach (var culture in Cultures)
        {
            foreach (var page in new[] { 1, 2, 3 })
            {
                foreach (var size in new[] { 6, 10, 12, 20, 24 })
                    cache.Remove($"pub:business:index:{culture}:{page}:{size}");
            }
        }
    }

    public static void BustHome(ICacheService cache)
    {
        foreach (var culture in Cultures)
        {
            cache.Remove($"pub:numbers:{PublicStaticIds.Sections.MiningSectorWorkforceHomeSectionId}:{culture}");
            cache.Remove($"pub:section-cards:{PublicStaticIds.Sections.MiningFacilitySection}:{culture}");
            cache.Remove($"pub:section-cards:{PublicStaticIds.Sections.LogisticsCompaniesSectionId}:{culture}");
            cache.Remove($"pub:news:latest:{culture}");
            cache.Remove($"pub:mining-maps:{culture}");
            cache.Remove($"pub:about:{culture}");
            cache.Remove($"pub:home-research:{culture}");
        }
    }
}
