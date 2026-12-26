using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.DTOs.Recommendation;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface IRecommendationService
    {
        Task AddRecommendationAsync(RecommendationDto Recommendation);
        Task<PagedEntityResponseDto<Recommendation>> Getpaged(int pageNumber = 1, int pageSize = 10);
        Task delete(int id);

    }
}
