using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Repositories
{
    public class RecommendationRepository : BaseRepository<Recommendation>, IRecommendationRepository
    {
        public RecommendationRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }

         



    }
}
