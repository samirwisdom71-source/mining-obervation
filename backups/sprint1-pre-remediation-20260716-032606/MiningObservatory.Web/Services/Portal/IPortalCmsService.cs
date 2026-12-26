using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalCmsService
{
    Task<PortalSectionEditModel> LoadSectionAsync(string staticId, CancellationToken cancellationToken = default);
    Task SaveSectionAsync(PortalSectionEditModel model, CancellationToken cancellationToken = default);

    Task<PortalNumberSectionEditModel> LoadNumberSectionAsync(string staticId, CancellationToken cancellationToken = default);
    Task SaveNumberSectionAsync(PortalNumberSectionEditModel model, CancellationToken cancellationToken = default);
    Task DeleteNumberCardAsync(int id, CancellationToken cancellationToken = default);

    Task<PortalPageHeaderEditModel> LoadPageHeaderAsync(string pageId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SavePageHeaderAsync(PortalPageHeaderEditModel model, CancellationToken cancellationToken = default);
}
