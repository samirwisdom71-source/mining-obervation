using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models.MineralUi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface IMineralsRepository: IAsyncRepository<Mineral>
    {
        public Task<Mineral> GetMineralTree(int id);
        public Task<MineralsUiDto> GetMineralTreeForLang(int id, string lang);
    }
}
