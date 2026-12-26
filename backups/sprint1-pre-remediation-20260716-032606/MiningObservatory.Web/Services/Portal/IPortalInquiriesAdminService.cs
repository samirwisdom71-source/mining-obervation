using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalInquiriesAdminService
{
    Task<PagedEntityResponseDto<Recommendation>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
