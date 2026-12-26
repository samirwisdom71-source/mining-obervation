using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.DAL.Repositories
{
    public class CompanyProfileRepository : BaseRepository<CompanyProfile>, ICompanyProfileRepository
    {
        public CompanyProfileRepository(ApplicationContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationContext _dbContext { get; }

        public async Task<CompanyProfile> GetCompanyProfileByCompanyIdAsync(string companyId)
        {
            return await _dbContext.Companies.Include(c => c.Products).FirstOrDefaultAsync(x => x.CompanyId == companyId);

        }
      

        public async Task<CompanyProfile> GetCompanyProfileIdTreeAsync(int id)
        {
            return await _dbContext.Companies.Include(c => c.Products).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PagedEntityResponseDto<CompanyProfilePagedDto>> GetPagedApprovedCompanyProfileReponseAsync(int page, int size)
        {
            var response = new PagedEntityResponseDto<CompanyProfilePagedDto>();
            var query = _dbContext.Set<CompanyProfile>().AsNoTracking().Where(x => x.IsApproved);
            var paginator = PaginationService.GetPaginationMetadata(page, size, await query.CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.CompanyName)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new CompanyProfilePagedDto
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    CompanyName = x.CompanyName,
                    CompanyNameEn = x.CompanyNameEn,
                    NoProduct = x.NoProduct,
                    NoProject = x.NoProject,
                    ProfileImage = x.ProfileImage,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    LayerType = x.LayerType,
                    DisplayOrder = x.DisplayOrder,
                })
                .ToListAsync();
            return response;
        }

        public async Task<IReadOnlyList<CompanyProfilePagedDto>> GetApprovedMapMarkersAsync(int take = 150)
        {
            return await _dbContext.Set<CompanyProfile>()
                .AsNoTracking()
                .Where(x => x.IsApproved
                            && x.Latitude != null && x.Longitude != null
                            && x.Latitude > 0 && x.Longitude > 0)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .Take(take)
                .Select(x => new CompanyProfilePagedDto
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    CompanyName = x.CompanyName,
                    CompanyNameEn = x.CompanyNameEn,
                    ProfileImage = x.ProfileImage,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    LayerType = x.LayerType,
                    DisplayOrder = x.DisplayOrder
                })
                .ToListAsync();
        }

        public async Task<PagedEntityResponseDto<CompanyProfile>> GetPagedCompanyProfileReponseAsync(int page, int size)
        {
            var response = new PagedEntityResponseDto<CompanyProfile>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.Set<CompanyProfile>().CountAsync(x=>!x.IsDeleted));
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.Set<CompanyProfile>()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .AsNoTracking()
                .ToListAsync();
            return response;
        }

        public async Task<PagedEntityResponseDto<CompanyProfileAdminListItem>> GetPagedCompanyProfileListAsync(int page, int size, string? search = null)
        {
            var query = _dbContext.Companies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    x.CompanyName.Contains(term)
                    || (x.CompanyNameEn != null && x.CompanyNameEn.Contains(term)));
            }

            var total = await query.CountAsync();
            var paginator = PaginationService.GetPaginationMetadata(page, size, total);

            var response = new PagedEntityResponseDto<CompanyProfileAdminListItem>
            {
                PageSize = size,
                Page = page,
                NoRecords = paginator.NoRecords,
                TotalRecords = paginator.TotalRecords,
                TotalPages = paginator.TotalPages,
                data = await query
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.CompanyName)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .Select(x => new CompanyProfileAdminListItem
                    {
                        Id = x.Id,
                        CompanyId = x.CompanyId,
                        CompanyName = x.CompanyName,
                        CompanyNameEn = x.CompanyNameEn,
                        IsApproved = x.IsApproved,
                        DisplayOrder = x.DisplayOrder
                    })
                    .ToListAsync()
            };

            return response;
        }

        public async Task ToggleCompanyVisiability(string id, bool status)
        {
            var entityToBeUpdate = await _dbContext.Companies.Where(x => x.CompanyId == id).FirstOrDefaultAsync();
            if (entityToBeUpdate is null) 
            {
                throw new NotFoundException(typeof(ApplicationUser).Name,id);
            }
            entityToBeUpdate.IsApproved = status;
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateCompanyViews(int id)
        {
            var entityToBeUpdate = await _dbContext.Companies.FindAsync(id);
            if (entityToBeUpdate is null)
            {
                throw new NotFoundException(nameof(entityToBeUpdate), id);
            }
            entityToBeUpdate.Views = (entityToBeUpdate.Views ?? 0);
            entityToBeUpdate.Views=entityToBeUpdate.Views+1;
            await _dbContext.SaveChangesAsync();

        }
    }
}
