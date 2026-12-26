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
    public interface IStudyRepository : IAsyncRepository<Study>
    {
        public Task<PagedEntityResponseDto<Study>> GetPagedStudyWithCategorReponseAsync(int page, int size);
        public Task<PagedEntityResponseDto<Study>> GetPagedStudyForCategoryAsync(int CategoryId, int page, int size);
        public Task<Study> GetByIdWithCategoryAsync(int id);
        public Task ToggleStudyVisibilityAsync(int id, bool status);
        public Task<PagedEntityResponseDto<Study>> GetApprovedStudyAsync(int page, int size);
        public  Task<int> StudyByCategoryCount(int categoryId);
    }
}
