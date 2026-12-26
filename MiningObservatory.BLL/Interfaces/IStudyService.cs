using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
namespace MiningObservatory.BLL.Interfaces
{
    public interface IStudyService :ICrudService<Study>
    {

        //Get paginated news items if pagination is needed
        Task<PagedEntityResponseDto<Study>> GetPagedStudiesAsync(int pageNumber, int pageSize);
        Task ToggleStudyVisibilityAsync(int id, bool status);
        Task<PagedEntityResponseDto<Study>> GetPagedStudiesForCategoryAsync(int CategoryId,int pageNumber, int pageSize);

        Task<PagedEntityResponseDto<StudyResponseDTOUI>> GetApprovedStudyAsync(int page, int size);
        Task<StudyResponseDTOUI> ReadAsyncUIFroLang(int id);
    }
}
