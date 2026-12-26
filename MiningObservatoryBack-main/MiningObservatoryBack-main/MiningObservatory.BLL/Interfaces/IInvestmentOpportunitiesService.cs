using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface IInvestmentOpportunitiesService
    {
        Task<InvestmentOpportunitiesDto>  AddInvestmentOpportunitiesAsync (InvestmentOpportunitiesDto  investmentOpportunitiesDto);
        Task<IEnumerable<InvestmentOpportunitiesDto>> GetAllNewsAsync();
        Task UpdateInvestmentOpportunitiesAsync(InvestmentOpportunitiesDto investmentOpportunitiesDto, int Id);
        Task DeleteInvestmentOpportunitiesAsync(int id);
        Task ToggleInvestmentOpportunitiesVisibilityAsync(int id, bool status);
        Task<InvestmentOpportunities> GetById(int id);
     
        //Get paginated news items if pagination is needed
        Task<PagedEntityResponseDto<InvestmentOpportunities>> GetPagedInvestmentOpportunitiesAsync(int pageNumber, int pageSize);
        Task<PagedEntityResponseDto<InvestmentOpportunities>> GetApprovedInvestmentOpportunities(int pageNumber, int pageSize);

        //Search for news items by title or other criteria
        
        
        
    }
}
