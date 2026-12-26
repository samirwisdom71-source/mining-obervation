using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalMapsAdminService
{
    Task<PagedEntityResponseDto<MiningAreaMap>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PortalMapEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(PortalMapEditModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
