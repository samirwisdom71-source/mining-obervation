using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalStudiesAdminService
{
    Task<PagedEntityResponseDto<StudyResponseDTO>> GetPagedStudiesAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<StudyResponseDTO> GetStudyDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<PortalStudyEditModel> LoadStudyEditModelAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveStudyAsync(PortalStudyEditModel model, CancellationToken cancellationToken = default);
    Task DeleteStudyAsync(int id, CancellationToken cancellationToken = default);
    Task ToggleVisibilityAsync(int id, bool published, CancellationToken cancellationToken = default);

    Task<IEnumerable<StudyCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<StudyCategory> GetCategoryAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveCategoryAsync(PortalCategoryEditModel model, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
}
