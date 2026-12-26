using System.Diagnostics;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services;

/// <summary>
/// Loads public page aggregates using isolated DI scopes so independent DB work
/// can run in parallel without sharing a scoped DbContext.
/// </summary>
public interface IPublicPageComposer
{
    Task<(HomeIndexViewModel Model, IReadOnlyList<TimingEntry> Timings)> ComposeHomeAsync(
        string apiBaseUrl, bool isRtl, IConfiguration configuration, CancellationToken cancellationToken = default);

    Task<(FacilitiesIndexViewModel Model, IReadOnlyList<TimingEntry> Timings)> ComposeFacilitiesAsync(
        string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default);
}

public sealed record TimingEntry(string Name, long ElapsedMs);

public sealed class PublicPageComposer(
    IServiceScopeFactory scopeFactory,
    ICacheServiceBridge cache,
    ILogger<PublicPageComposer> logger) : IPublicPageComposer
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(2);

    public async Task<(HomeIndexViewModel Model, IReadOnlyList<TimingEntry> Timings)> ComposeHomeAsync(
        string apiBaseUrl, bool isRtl, IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var culture = isRtl ? "ar" : "en";
        var timings = new List<TimingEntry>();
        var total = Stopwatch.StartNew();

        var workforceTask = Timed(timings, "workforce", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:numbers:{PublicStaticIds.Sections.MiningSectorWorkforceHomeSectionId}:{culture}",
                () => loader.LoadNumbersSectionAsync(PublicStaticIds.Sections.MiningSectorWorkforceHomeSectionId, cancellationToken),
                CacheTtl), cancellationToken));

        var facilitiesTask = Timed(timings, "facilities-preview", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:section-cards:{PublicStaticIds.Sections.MiningFacilitySection}:{culture}",
                () => loader.LoadSectionMetricsCardsOnlyAsync(PublicStaticIds.Sections.MiningFacilitySection, cancellationToken),
                CacheTtl), cancellationToken));

        var logisticsTask = Timed(timings, "logistics", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:section-cards:{PublicStaticIds.Sections.LogisticsCompaniesSectionId}:{culture}",
                () => loader.LoadSectionMetricsCardsOnlyAsync(PublicStaticIds.Sections.LogisticsCompaniesSectionId, cancellationToken),
                CacheTtl), cancellationToken));

        var newsTask = Timed(timings, "news", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:news:latest:{culture}",
                () => loader.LoadLatestNewsAsync(apiBaseUrl, isRtl, cancellationToken),
                CacheTtl), cancellationToken));

        var mapsTask = Timed(timings, "mining-maps", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:mining-maps:{culture}",
                () => loader.LoadMiningMapsAsync(apiBaseUrl, isRtl, cancellationToken),
                CacheTtl), cancellationToken));

        var aboutTask = Timed(timings, "about", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:about:{culture}",
                () => loader.LoadAboutObservatoryAsync(apiBaseUrl, isRtl, cancellationToken),
                CacheTtl), cancellationToken));

        // Map markers deferred to JSON endpoint — keep SSR light.
        await Task.WhenAll(workforceTask, facilitiesTask, logisticsTask, newsTask, mapsTask, aboutTask);

        SearchScaffoldViewModel search;
        var searchSw = Stopwatch.StartNew();
        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            var loader = scope.ServiceProvider.GetRequiredService<IPublicContentLoader>();
            search = loader.BuildSearchScaffold(isRtl, configuration);
        }
        searchSw.Stop();
        timings.Add(new TimingEntry("search-scaffold", searchSw.ElapsedMilliseconds));

        total.Stop();
        timings.Add(new TimingEntry("home-total", total.ElapsedMilliseconds));
        logger.LogInformation("Home compose timings: {Timings}", string.Join(", ", timings.Select(t => $"{t.Name}={t.ElapsedMs}ms")));

        var model = new HomeIndexViewModel
        {
            ApiBaseUrl = apiBaseUrl,
            IsRtl = isRtl,
            WorkforceNumbers = await workforceTask,
            MiningFacilitiesPreview = await facilitiesTask,
            LogisticsCompanies = await logisticsTask,
            LatestNews = await newsTask,
            MiningMaps = await mapsTask,
            MapMarkers = Array.Empty<FacilityMapMarkerViewModel>(),
            About = await aboutTask,
            Search = search
        };

        return (model, timings);
    }

    public async Task<(FacilitiesIndexViewModel Model, IReadOnlyList<TimingEntry> Timings)> ComposeFacilitiesAsync(
        string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default)
    {
        var culture = isRtl ? "ar" : "en";
        var timings = new List<TimingEntry>();
        var total = Stopwatch.StartNew();

        var headerTask = Timed(timings, "page-header", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:header:{PublicStaticIds.Pages.FacilityManagement}:{culture}",
                () => loader.LoadPageHeaderAsync(PublicStaticIds.Pages.FacilityManagement, cancellationToken),
                CacheTtl), cancellationToken));

        var miningTask = Timed(timings, "mining-facility", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:section:{PublicStaticIds.Sections.MiningFacilitySection}:{culture}",
                () => loader.LoadSectionMetricsAsync(PublicStaticIds.Sections.MiningFacilitySection, cancellationToken),
                CacheTtl), cancellationToken));

        var activityTask = Timed(timings, "by-activity", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:section:{PublicStaticIds.Sections.MiningfacilitiesByActivityId}:{culture}",
                () => loader.LoadSectionMetricsAsync(PublicStaticIds.Sections.MiningfacilitiesByActivityId, cancellationToken),
                CacheTtl), cancellationToken));

        var workforceTask = Timed(timings, "workforce", () => RunIsolated(async loader =>
            await cache.GetOrCreateAsync(
                $"pub:numbers:{PublicStaticIds.Sections.MiningSectorWorkforceSectionId}:{culture}",
                () => loader.LoadNumbersSectionAsync(PublicStaticIds.Sections.MiningSectorWorkforceSectionId, cancellationToken),
                CacheTtl), cancellationToken));

        await Task.WhenAll(headerTask, miningTask, activityTask, workforceTask);

        total.Stop();
        timings.Add(new TimingEntry("facilities-total", total.ElapsedMilliseconds));
        logger.LogInformation("Facilities compose timings: {Timings}", string.Join(", ", timings.Select(t => $"{t.Name}={t.ElapsedMs}ms")));

        var model = new FacilitiesIndexViewModel
        {
            IsRtl = isRtl,
            ApiBaseUrl = apiBaseUrl,
            PageHeader = await headerTask ?? new PageHeaderViewModel(),
            MiningFacilityData = await miningTask,
            MiningfacilitiesByActivity = await activityTask,
            WorkforceNumbers = await workforceTask,
            MapMarkers = Array.Empty<FacilityMapMarkerViewModel>()
        };

        return (model, timings);
    }

    private async Task<T> RunIsolated<T>(Func<IPublicContentLoader, Task<T>> work, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var loader = scope.ServiceProvider.GetRequiredService<IPublicContentLoader>();
        return await work(loader);
    }

    private static async Task<T> Timed<T>(List<TimingEntry> timings, string name, Func<Task<T>> work, CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await work();
        }
        finally
        {
            sw.Stop();
            lock (timings)
            {
                timings.Add(new TimingEntry(name, sw.ElapsedMilliseconds));
            }
        }
    }
}

/// <summary>Thin bridge so Web can use BLL ICacheService without circular naming issues.</summary>
public interface ICacheServiceBridge
{
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan ttl);
    void Remove(string key);
}

public sealed class CacheServiceBridge(MiningObservatory.BLL.Interfaces.ICacheService cache) : ICacheServiceBridge
{
    public Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan ttl) =>
        cache.GetOrCreateAsync(key, factory, ttl);

    public void Remove(string key) => cache.Remove(key);
}
