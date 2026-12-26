using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Services.Search;

namespace MiningObservatory.Web.Infrastructure.Health;

public sealed class AlgoliaConfigurationHealthCheck : IHealthCheck
{
    private readonly IAlgoliaSearchService _search;
    private readonly AlgoliaConfigCustom _config;

    public AlgoliaConfigurationHealthCheck(IAlgoliaSearchService search, IOptions<AlgoliaConfigCustom> config)
    {
        _search = search;
        _config = config.Value;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_search.IsConfigured)
            return Task.FromResult(HealthCheckResult.Healthy("Algolia AppId, SearchAPIKey, and Index are configured."));

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(_config.AppId)) missing.Add("AppId");
        if (string.IsNullOrWhiteSpace(_config.SearchAPIKey)) missing.Add("SearchAPIKey");
        if (string.IsNullOrWhiteSpace(_config.Index)) missing.Add("Index");

        return Task.FromResult(HealthCheckResult.Degraded(
            $"Algolia not fully configured (missing: {string.Join(", ", missing)}). Search will return empty results."));
    }
}
