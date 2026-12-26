using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalCompaniesAdminService
{
    Task<PagedEntityResponseDto<CompanyProfileAdminListItem>> GetPagedListAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<PortalCompanyEditModel> LoadEditModelAsync(int profileId, CancellationToken cancellationToken = default);
    Task<PortalCompanyEditModel> LoadEditModelByAccountIdAsync(string accountId, CancellationToken cancellationToken = default);
    Task SaveAsync(PortalCompanyEditModel model, CancellationToken cancellationToken = default);
    Task ToggleVisibilityAsync(string companyAccountId, bool published, CancellationToken cancellationToken = default);
    Task DeleteAsync(int profileId, CancellationToken cancellationToken = default);
}
