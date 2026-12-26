using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;



namespace MiningObservatory.DAL.Repositories
{
    public class StudyRepository : BaseRepository<Study>, IStudyRepository
    {
        public StudyRepository(ApplicationContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationContext _dbContext { get; }

        public async Task<Study> GetByIdWithCategoryAsync(int id)
        {
            Study studyEntity = await _dbContext.Set<Study>().Include(x => x.Category).Include(x=>x.Attachments).FirstOrDefaultAsync(x => x.Id == id);
            return studyEntity;
        }
     

        public async Task<int>  StudyByCategoryCount(int categoryId)
        {
          return  await _dbContext.Set<Study>().Where(x=>x.CategoryId==categoryId).CountAsync();
        }
        public async Task<PagedEntityResponseDto<Study>> GetPagedStudyForCategoryAsync(int CategoryId, int page, int size)
        {
            var response = new PagedEntityResponseDto<Study>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.Set<Study>().CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.Set<Study>().Include(x => x.Category).Include(x=>x.Attachments).Where(x =>x.CategoryId== CategoryId).Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
            return response;

        }

        public async Task<PagedEntityResponseDto<Study>> GetApprovedStudyAsync(int page, int size)
        {
            var response = new PagedEntityResponseDto<Study>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.Set<Study>().Where(x => x.IsApproved).CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.Set<Study>().Include(x => x.Category).Where(x => x.IsApproved).Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
            return response;
        }














        public async Task ToggleStudyVisibilityAsync(int id, bool status)
        {
            var studyToBeUpdated = await _dbContext.Set<Study>().FindAsync(id);
            if (studyToBeUpdated is null)
            {
                throw new NotFoundException(nameof(studyToBeUpdated), id);
            }
            studyToBeUpdated.IsApproved = status;
            await _dbContext.SaveChangesAsync();
        }

     
        async Task<PagedEntityResponseDto<Study>> IStudyRepository.GetPagedStudyWithCategorReponseAsync(int page, int size)
        {
            var response = new PagedEntityResponseDto<Study>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.Set<Study>().CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.Set<Study>().Include(x => x.Category).Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
            return response;

        }


    }
}
