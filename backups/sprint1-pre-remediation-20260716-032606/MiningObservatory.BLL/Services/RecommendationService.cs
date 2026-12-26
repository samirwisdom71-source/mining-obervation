using AutoMapper;
using MiningObservatory.BLL.DTOs.Recommendation;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public class RecommendationService : IRecommendationService
    {
        public RecommendationService(IRecommendationRepository recommendationRepository, IMapper mapper)
        {
            _recommendationRepository = recommendationRepository;
            _mapper = mapper;
        }

        public IRecommendationRepository _recommendationRepository { get; }
        public IMapper _mapper { get; }

        public async Task AddRecommendationAsync(RecommendationDto Recommendation)
        {
            await _recommendationRepository.AddAsync(_mapper.Map<Recommendation>(Recommendation));
        }

        public async Task<PagedEntityResponseDto<Recommendation>> Getpaged(int pageNumber = 1, int pageSize = 10)
        {
            return await _recommendationRepository.GetPagedReponseAsync(pageNumber, pageSize);
        }

        public async Task delete(int id)
        {
            var entity = await _recommendationRepository.GetByIdAsync(id);
            if (entity is  null)
            {
                throw new BadRequestException($"لا يوجد إستفسار برقم {id}");
            }
            await _recommendationRepository.DeleteAsync(entity);
        }


    }
}
