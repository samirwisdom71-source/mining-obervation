using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Repositories
{
    public class InvestmentOpportunitiesRepository : BaseRepository<InvestmentOpportunities>, IInvestmentOpportunitiesRepository
    {
        public InvestmentOpportunitiesRepository(ApplicationContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationContext _dbContext { get; }

        public async Task<PagedEntityResponseDto<InvestmentOpportunities>> GetApprovedInvestmentOpportunities(int page, int size)
        {
            var response = new PagedEntityResponseDto<InvestmentOpportunities>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.InvestmentOpportunities.Where(x => x.IsApproved).CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.InvestmentOpportunities.Where(x => x.IsApproved).Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
            return response;
        }

        public async Task ToggleInvestmentOpportunitiesVisibilityAsync(int id, bool status)
        {
            var investmentToBeUpdated = await _dbContext.InvestmentOpportunities.FindAsync(id);
            if (investmentToBeUpdated is null)
            {
                throw new NotFoundException(nameof(investmentToBeUpdated), id);
            }
            investmentToBeUpdated.IsApproved = status;
            await _dbContext.SaveChangesAsync();
        }
    }
}
