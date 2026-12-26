using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.BLL.Interfaces
{
    public interface INewsService
    {

        Task<News> AddNewsAsync(AddNewsDto news);
        Task<IEnumerable<News>> GetAllNewsAsync();
        Task UpdateNewsAsync(UpdateNewsDto news);
        Task DeleteNewsAsync(int id);



        Task ToggleNewsVisibilityAsync(int id, bool status);
        Task<IEnumerable<NewResponseDtoUI>> GetLatestNewsAsync();
        Task<NewResponseDto> GetById(int id);
        Task<PagedEntityResponseDto<NewsUiDto>> GetPagedApprovedNewsAsync(int pageNumber, int pageSize);


        //Get paginated news items if pagination is needed
        Task<PagedEntityResponseDto<News>> GetPagedNewsAsync(int pageNumber, int pageSize);

        //Search for news items by title or other criteria
        Task<IEnumerable<News>> SearchNewsAsync(string keyword);

        public  Task<NewResponseDtoUI> GetByIdForLang(int id);

    }
}
