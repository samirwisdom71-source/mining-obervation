using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalMineralsAdminService
{
    Task<PagedEntityResponseDto<Mineral>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MineralsResponseDto?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(PortalMineralEditModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
