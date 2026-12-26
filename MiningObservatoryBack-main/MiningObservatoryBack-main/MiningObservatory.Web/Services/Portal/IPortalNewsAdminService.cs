using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalNewsAdminService
{
    Task<PagedEntityResponseDto<News>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<NewResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PortalNewsEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(PortalNewsEditModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task TogglePublishAsync(int id, bool published, CancellationToken cancellationToken = default);
}
