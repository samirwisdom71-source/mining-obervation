using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface IStaticRepository
    {
        public Task UpdatePageHeaderAsync(PageHeader pageHeader);
        public Task<PageHeader> GetPageHeaderByStaticIdAsync(string staticId);
        public Task<PageHeaderDTOUI> GetPageHeaderByStaticIdForLangAsync(string staticId, string lang);
    }


}
