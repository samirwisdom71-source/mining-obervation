using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalInquiriesAdminService : IPortalInquiriesAdminService
{
    private readonly IRecommendationService _recommendations;

    public PortalInquiriesAdminService(IRecommendationService recommendations) => _recommendations = recommendations;

    public Task<PagedEntityResponseDto<Recommendation>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _recommendations.Getpaged(page, pageSize);

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _recommendations.delete(id);
}
