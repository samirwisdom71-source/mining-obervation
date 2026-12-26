using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services.Search;

public interface IAlgoliaSearchService
{
    bool IsConfigured { get; }
    Task<IReadOnlyList<AlgoliaHitViewModel>> SearchAsync(string query, int maxHits = 12, CancellationToken cancellationToken = default);
}
