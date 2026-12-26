using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface IInvestmentOpportunitiesRepository : IAsyncRepository<InvestmentOpportunities>
    {
        public Task<PagedEntityResponseDto<InvestmentOpportunities>> GetApprovedInvestmentOpportunities(int page, int size);
        public  Task ToggleInvestmentOpportunitiesVisibilityAsync(int id, bool status);
        
    }
}
