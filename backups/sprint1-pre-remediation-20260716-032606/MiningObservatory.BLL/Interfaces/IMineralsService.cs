using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.Response;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.DAL.Models.MineralUi;


namespace MiningObservatory.BLL.Interfaces
{
    public interface IMineralsService
    {
        Task<Mineral> AddMineralsAsync(MineralsDto news);
        Task<IEnumerable<MineralsDto>> GetMineralsAsync(int id);
        Task UpdateMineralsAsync(MineralsUpdateDto mineral);
        Task DeleteMineralsAsync(int id);
        public Task<PagedEntityResponseDto<MineralsUiDto>> GetPagedMineralsForLangAsync(int pageNumber, int pageSize);
        Task<ApiResponse<MineralsResponseDto>> GetMineralTree(int id);
        Task<PagedEntityResponseDto<Mineral>> GetPagedMineralsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<MineralsUiDto>> GetMineralTreeForLang(int id);


    }
}
