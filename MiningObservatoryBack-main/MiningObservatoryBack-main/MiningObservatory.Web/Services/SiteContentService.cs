using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Enum;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services;

public interface ISiteContentService
{
    Task<AboutObservatoryViewModel> GetAboutAssetAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default);
    Task<string> GetUiLabelAsync(string key, bool isRtl, string fallbackAr, string fallbackEn, CancellationToken cancellationToken = default);
    Task<SiteContentAsset?> GetAssetByKeyAsync(string key, CancellationToken cancellationToken = default);
    Task SaveAboutAssetMetaAsync(SiteContentAsset asset, CancellationToken cancellationToken = default);
    Task SaveUiLabelAsync(UiLabelSetting label, CancellationToken cancellationToken = default);
    Task<UiLabelSetting?> GetUiLabelEntityAsync(string key, CancellationToken cancellationToken = default);
    Task<(string Heading, string Lead)> GetHomeResearchCopyAsync(bool isRtl, CancellationToken cancellationToken = default);
}

public sealed class SiteContentService(
    IDbContextFactory<ApplicationContext> dbFactory,
    ILogger<SiteContentService> logger,
    MiningObservatory.BLL.Interfaces.ICacheService cache,
    IPublicMediaResolver media) : ISiteContentService
{
    public const string AboutObservatoryImageKey = "about-observatory-image";
    public const string TransactionsLabelKey = "kpi-transactions-label";
    public const string AboutHeadingKey = "about-observatory-heading";
    public const string AboutMiningSectorKey = "about-mining-sector";
    public const string AboutFnrcKey = "about-fnrc";
    public const string HomeResearchKey = "home-research-studies";

    public static UiLabelSetting DefaultAboutHeading() => new()
    {
        Key = AboutHeadingKey,
        LabelAr = "عن المرصد",
        LabelEn = "About the Observatory",
        IsActive = true
    };

    public static UiLabelSetting DefaultAboutMiningSector() => new()
    {
        Key = AboutMiningSectorKey,
        LabelAr = "قطاع التعدين",
        LabelEn = "Mining Sector",
        DescriptionAr = "تعتبر صناعة التعدين بإمارة الفجيرة أحد أهم قاطرات التنمية الاقتصادية للإمارة. وبالتعريف المستمر حول الفرص الواعدة والبيانات المفتوحة المحددة والمصنفة التي يمتلكها القطاع، يمكن مضاعفة العوائد الاستثمارية والفرص المستقبلية لهذا القطاع بشكل إيجابي.",
        DescriptionEn = "The mining industry in the Emirate of Fujairah is one of the most important drivers of economic development in the emirate. By continuously identifying promising opportunities and utilizing the classified and defined open data that the sector possesses, the investment returns and future opportunities for this sector can be positively multiplied.",
        IsActive = true
    };

    public static UiLabelSetting DefaultAboutFnrc() => new()
    {
        Key = AboutFnrcKey,
        LabelAr = "مؤسسة الفجيرة للموارد الطبيعية",
        LabelEn = "Fujairah Natural Resources Corporation",
        DescriptionAr = "تقود المؤسسة قطاع التعدين نحو بناء صناعات تحويلية تضاعف من قيمة هذا القطاع الاقتصادية. وبمشاركة مجموعة من البيانات المحددة والمصنفة، يمكن لتلك البيانات جذب المزيد من الصناعات المبتكرة والتي تعزز من تحقيق استراتيجيات المؤسسة أو استشراف مستقبل الصناعات التعدينية.",
        DescriptionEn = "The corporation leads the mining sector towards building transformative industries that multiply the economic value of this sector. By sharing a set of defined and classified data, this data can attract more innovative industries that enhance the achievement of the corporation's strategies or envision the future of the mining industries.",
        IsActive = true
    };

    public static UiLabelSetting DefaultHomeResearch() => new()
    {
        Key = HomeResearchKey,
        LabelAr = "أبحاث ودراسات",
        LabelEn = "Research and Studies",
        DescriptionAr = "حلول رقمية وأدوات مبتكرة لتسهيل عملية الاستثمار حيث نقدم تجربة ذكية وتقنيات حديثة عبر منصتنا لمساعدة المستثمرين على المنافسة والتقدم. تُعتبر إمارة الفجيرة في الإمارات العربية المتحدة واحدة من المناطق الرئيسية التي تملك ثروات طبيعية غنية، خاصةً في مجال التعدين.",
        DescriptionEn = "Digital solutions and innovative tools to facilitate the investment process, offering a smart experience and modern technologies through our platform to help investors compete and advance. Fujairah, in the United Arab Emirates, is considered one of the main regions with rich natural resources, particularly in the field of mining.",
        IsActive = true
    };

    private void BustPublicCaches()
    {
        PublicCacheBuster.BustHome(cache);
        cache.Remove("pub:about:ar");
        cache.Remove("pub:about:en");
        cache.Remove("pub:home-research:ar");
        cache.Remove("pub:home-research:en");
        cache.Remove($"pub:label:{TransactionsLabelKey}:ar");
        cache.Remove($"pub:label:{TransactionsLabelKey}:en");
        cache.Remove("pub:label:business-why-invest-title:ar");
        cache.Remove("pub:label:business-why-invest-title:en");
        for (var i = 1; i <= 5; i++)
        {
            cache.Remove($"pub:label:business-why-invest-{i}:ar");
            cache.Remove($"pub:label:business-why-invest-{i}:en");
        }
        foreach (var culture in new[] { "ar", "en" })
        {
            foreach (var page in new[] { 1, 2, 3 })
            {
                foreach (var size in new[] { 6, 10, 12, 20, 24 })
                    cache.Remove($"pub:business:index:{culture}:{page}:{size}");
            }
        }
        // Section VMs embed the transactions label — bust Home cards + Facilities section caches.
        foreach (var culture in new[] { "ar", "en" })
        {
            cache.Remove($"pub:section:{PublicStaticIds.Sections.MiningFacilitySection}:{culture}");
            cache.Remove($"pub:section:{PublicStaticIds.Sections.MiningfacilitiesByActivityId}:{culture}");
            cache.Remove($"pub:section-cards:{PublicStaticIds.Sections.MiningFacilitySection}:{culture}");
            cache.Remove($"pub:section-cards:{PublicStaticIds.Sections.LogisticsCompaniesSectionId}:{culture}");
        }
    }

    public async Task<AboutObservatoryViewModel> GetAboutAssetAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default)
    {
        var heading = DefaultAboutHeading();
        var mining = DefaultAboutMiningSector();
        var fnrc = DefaultAboutFnrc();
        var model = new AboutObservatoryViewModel
        {
            RequiresOfficialAsset = true,
            AltText = isRtl
                ? "صورة عن مرصد الفجيرة التعديني (بانتظار أصل معتمد)"
                : "About Fujairah Mining Observatory (pending approved asset)",
            ImageSrc = "/images/home-research-illustration.svg",
            Heading = Pick(isRtl, heading.LabelAr, heading.LabelEn),
            MiningSectorTitle = Pick(isRtl, mining.LabelAr, mining.LabelEn),
            MiningSectorText = Pick(isRtl, mining.DescriptionAr, mining.DescriptionEn),
            FnrcTitle = Pick(isRtl, fnrc.LabelAr, fnrc.LabelEn),
            FnrcText = Pick(isRtl, fnrc.DescriptionAr, fnrc.DescriptionEn)
        };

        try
        {
            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
            var asset = await db.SiteContentAssets.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Key == AboutObservatoryImageKey && a.IsActive, cancellationToken);

            var keys = new[] { AboutHeadingKey, AboutMiningSectorKey, AboutFnrcKey };
            var labels = await db.UiLabelSettings.AsNoTracking()
                .Where(x => keys.Contains(x.Key) && x.IsActive)
                .ToListAsync(cancellationToken);

            var headingRow = labels.FirstOrDefault(x => x.Key == AboutHeadingKey);
            var miningRow = labels.FirstOrDefault(x => x.Key == AboutMiningSectorKey);
            var fnrcRow = labels.FirstOrDefault(x => x.Key == AboutFnrcKey);

            model.Heading = Pick(isRtl, headingRow?.LabelAr, headingRow?.LabelEn, heading.LabelAr, heading.LabelEn);
            model.MiningSectorTitle = Pick(isRtl, miningRow?.LabelAr, miningRow?.LabelEn, mining.LabelAr, mining.LabelEn);
            model.MiningSectorText = Pick(isRtl, miningRow?.DescriptionAr, miningRow?.DescriptionEn, mining.DescriptionAr, mining.DescriptionEn);
            model.FnrcTitle = Pick(isRtl, fnrcRow?.LabelAr, fnrcRow?.LabelEn, fnrc.LabelAr, fnrc.LabelEn);
            model.FnrcText = Pick(isRtl, fnrcRow?.DescriptionAr, fnrcRow?.DescriptionEn, fnrc.DescriptionAr, fnrc.DescriptionEn);

            if (asset is null)
                return model;

            model.RequiresOfficialAsset = asset.RequiresOfficialAsset;
            model.ContentNotes = asset.ContentNotes;
            model.AltText = isRtl
                ? (string.IsNullOrWhiteSpace(asset.AltTextAr) ? model.AltText : asset.AltTextAr)
                : (string.IsNullOrWhiteSpace(asset.AltTextEn) ? model.AltText : asset.AltTextEn);

            var file = !string.IsNullOrWhiteSpace(asset.ImageFileName)
                ? asset.ImageFileName
                : asset.FallbackImageFileName;

            if (!string.IsNullOrWhiteSpace(file))
            {
                if (file.StartsWith('/') || file.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    model.ImageSrc = file;
                else if (file.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
                         || file.Contains("home-", StringComparison.OrdinalIgnoreCase))
                    model.ImageSrc = $"/images/{file.TrimStart('/')}";
                else
                    model.ImageSrc = media.ResolveImageUrl(apiBaseUrl, PublicMediaKind.Generic, file);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to load About Observatory asset");
        }

        return model;
    }

    public async Task<string> GetUiLabelAsync(string key, bool isRtl, string fallbackAr, string fallbackEn, CancellationToken cancellationToken = default)
    {
        var culture = isRtl ? "ar" : "en";
        var cacheKey = $"pub:label:{key}:{culture}";
        try
        {
            return await cache.GetOrCreateAsync(cacheKey, async () =>
            {
                await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
                var row = await db.UiLabelSettings.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Key == key && x.IsActive, cancellationToken);
                if (row is null)
                    return isRtl ? fallbackAr : fallbackEn;
                var label = isRtl ? row.LabelAr : row.LabelEn;
                if (!string.IsNullOrWhiteSpace(label))
                    return label;
                return isRtl ? fallbackAr : fallbackEn;
            }, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to load UI label {Key}", key);
            return isRtl ? fallbackAr : fallbackEn;
        }
    }

    public async Task<SiteContentAsset?> GetAssetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
            return await db.SiteContentAssets.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Key == key, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to load SiteContentAsset {Key}", key);
            return null;
        }
    }

    public async Task SaveAboutAssetMetaAsync(SiteContentAsset asset, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var existing = asset.Id > 0
            ? await db.SiteContentAssets.FirstOrDefaultAsync(a => a.Id == asset.Id, cancellationToken)
            : null;
        existing ??= await db.SiteContentAssets.FirstOrDefaultAsync(a => a.Key == asset.Key, cancellationToken);
        if (existing is null)
        {
            existing = new SiteContentAsset
            {
                Key = asset.Key,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "portal",
                IsApproved = true,
                IsActive = true
            };
            db.SiteContentAssets.Add(existing);
        }

        existing.ImageFileName = asset.ImageFileName;
        existing.FallbackImageFileName = asset.FallbackImageFileName;
        existing.AltTextAr = asset.AltTextAr;
        existing.AltTextEn = asset.AltTextEn;
        existing.ContentNotes = asset.ContentNotes;
        existing.RequiresOfficialAsset = asset.RequiresOfficialAsset;
        existing.IsActive = asset.IsActive;
        existing.LastModifiedDate = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        BustPublicCaches();
    }

    public async Task SaveUiLabelAsync(UiLabelSetting label, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var existing = label.Id > 0
            ? await db.UiLabelSettings.FirstOrDefaultAsync(x => x.Id == label.Id, cancellationToken)
            : null;
        existing ??= await db.UiLabelSettings.FirstOrDefaultAsync(x => x.Key == label.Key, cancellationToken);

        if (existing is null)
        {
            existing = new UiLabelSetting
            {
                Key = label.Key,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "portal",
                IsApproved = true,
                IsActive = true
            };
            db.UiLabelSettings.Add(existing);
        }

        existing.LabelAr = label.LabelAr ?? string.Empty;
        existing.LabelEn = label.LabelEn ?? string.Empty;
        existing.DescriptionAr = label.DescriptionAr;
        existing.DescriptionEn = label.DescriptionEn;
        existing.RequiresDepartmentApproval = label.RequiresDepartmentApproval;
        existing.IsActive = label.IsActive;
        existing.LastModifiedDate = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        BustPublicCaches();
    }

    public async Task<UiLabelSetting?> GetUiLabelEntityAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
            return await db.UiLabelSettings.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to load UI label entity {Key}", key);
            return null;
        }
    }

    public async Task<(string Heading, string Lead)> GetHomeResearchCopyAsync(bool isRtl, CancellationToken cancellationToken = default)
    {
        var fallback = DefaultHomeResearch();
        var culture = isRtl ? "ar" : "en";
        try
        {
            return await cache.GetOrCreateAsync($"pub:home-research:{culture}", async () =>
            {
                await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
                var row = await db.UiLabelSettings.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Key == HomeResearchKey && x.IsActive, cancellationToken);
                var heading = Pick(isRtl, row?.LabelAr, row?.LabelEn, fallback.LabelAr, fallback.LabelEn);
                var lead = Pick(isRtl, row?.DescriptionAr, row?.DescriptionEn, fallback.DescriptionAr, fallback.DescriptionEn);
                return (heading, lead);
            }, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to load home research copy");
            return (Pick(isRtl, fallback.LabelAr, fallback.LabelEn), Pick(isRtl, fallback.DescriptionAr, fallback.DescriptionEn));
        }
    }

    private static string Pick(bool isRtl, string? ar, string? en) =>
        isRtl
            ? (string.IsNullOrWhiteSpace(ar) ? en ?? string.Empty : ar)
            : (string.IsNullOrWhiteSpace(en) ? ar ?? string.Empty : en);

    private static string Pick(bool isRtl, string? storedAr, string? storedEn, string? fallbackAr, string? fallbackEn)
    {
        var stored = isRtl ? storedAr : storedEn;
        if (!string.IsNullOrWhiteSpace(stored))
            return stored;
        return Pick(isRtl, fallbackAr, fallbackEn);
    }
}

public static class FacilityLayerLabels
{
    public static string Label(FacilityLayerType type, bool isRtl) => type switch
    {
        FacilityLayerType.MiningSector => isRtl ? "قطاع تعديني" : "Mining sector",
        FacilityLayerType.Quarry => isRtl ? "محجر" : "Quarry",
        FacilityLayerType.Factory => isRtl ? "مصنع" : "Factory",
        _ => isRtl ? "غير مصنّف" : "Unclassified"
    };
}
