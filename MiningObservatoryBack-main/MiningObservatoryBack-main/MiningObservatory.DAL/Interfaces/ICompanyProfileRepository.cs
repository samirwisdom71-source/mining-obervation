using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface ICompanyProfileRepository : IAsyncRepository<CompanyProfile>
    {

        public Task<CompanyProfile> GetCompanyProfileByCompanyIdAsync(string companyId);
        public Task ToggleCompanyVisiability(string id,bool status);
        public Task<CompanyProfile> GetCompanyProfileIdTreeAsync(int id);
        public Task UpdateCompanyViews(int id);
        public Task<PagedEntityResponseDto<CompanyProfile>> GetPagedCompanyProfileReponseAsync(int page, int size);
        Task<PagedEntityResponseDto<CompanyProfileAdminListItem>> GetPagedCompanyProfileListAsync(int page, int size, string? search = null);
        public Task<PagedEntityResponseDto<CompanyProfilePagedDto>> GetPagedApprovedCompanyProfileReponseAsync(int page, int size);
        Task<IReadOnlyList<CompanyProfilePagedDto>> GetApprovedMapMarkersAsync(int take = 150);
    }
}
