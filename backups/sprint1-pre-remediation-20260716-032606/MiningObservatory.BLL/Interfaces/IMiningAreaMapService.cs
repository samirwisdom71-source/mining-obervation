using MiningObservatory.BLL.DTOs.MiningAreaMap;
using MiningObservatory.BLL.DTOs.MiningAreaMap.update;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface IMiningAreaMapService
    {
        Task<MiningAreaMap?> GetByIdAsync(int id);

        Task<IReadOnlyList<MiningAreaMap>> GetAllAsync();

        Task<MiningAreaMap> CreateAsync(CreateMiningAreaMapDto miningAreaMap);

        Task UpdateAsync(UpdateMiningAreaMapDto dto);

        Task DeleteAsync(MiningAreaMap miningAreaMap);

        Task<PagedEntityResponseDto<MiningAreaMap>> GetPagedResponseAsync(int page, int size);
    }
}
