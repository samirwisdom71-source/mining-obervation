using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.BLL.Response;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface IStaticService
    {
        public Task<ApiResponse<PageHeader>> UpdatePageHeaderAsync(PageHeaderDto pageHeaderDto);
        public  Task<ApiResponse<PageHeader>> GetPageHeaderAsync(string pageId);
        public  Task<ApiResponse<PageHeaderDTOUI>> GetPageHeaderUiAsync(string pageId);
    }
}
