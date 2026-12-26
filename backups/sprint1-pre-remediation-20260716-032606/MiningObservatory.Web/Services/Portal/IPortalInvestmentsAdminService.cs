using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalInvestmentsAdminService
{
    Task<PagedEntityResponseDto<InvestmentOpportunities>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PortalInvestmentEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(PortalInvestmentEditModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task TogglePublishAsync(int id, bool published, CancellationToken cancellationToken = default);
}
