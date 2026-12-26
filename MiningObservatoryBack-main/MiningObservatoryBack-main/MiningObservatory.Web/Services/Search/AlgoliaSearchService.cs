using Algolia.Search.Clients;
using Algolia.Search.Models.Search;
using Microsoft.Extensions.Options;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services.Search;

public sealed class AlgoliaSearchService : IAlgoliaSearchService
{
    private readonly AlgoliaConfigCustom _config;
    private readonly ILogger<AlgoliaSearchService> _logger;

    public AlgoliaSearchService(IOptions<AlgoliaConfigCustom> config, ILogger<AlgoliaSearchService> logger)
    {
        _config = config.Value;
        _logger = logger;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_config.AppId) &&
        !string.IsNullOrWhiteSpace(_config.SearchAPIKey) &&
        !string.IsNullOrWhiteSpace(_config.Index);

    public async Task<IReadOnlyList<AlgoliaHitViewModel>> SearchAsync(string query, int maxHits = 12, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(query))
            return [];

        try
        {
            var client = new SearchClient(new SearchConfig(_config.AppId, _config.SearchAPIKey));
            var response = await client.SearchSingleIndexAsync<AlgoliaRecord>(
                _config.Index,
                new SearchParams(new SearchParamsObject { Query = query, HitsPerPage = maxHits }));

            return response.Hits.Select(h => new AlgoliaHitViewModel
            {
                Title = h.Title,
                TitleEn = h.TitleEn,
                Snippet = h.Content,
                Route = NormalizeRoute(h.Route),
                ImageUrl = h.ImageURL,
                TypeLabel = h.TertiaryText
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Algolia search failed for query {Query}", query);
            return [];
        }
    }

    private static string NormalizeRoute(string? route)
    {
        if (string.IsNullOrWhiteSpace(route)) return "/";
        return route.StartsWith('/') ? route : "/" + route;
    }
}
