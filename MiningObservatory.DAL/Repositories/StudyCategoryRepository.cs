using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Repositories
{
    public class StudyCategoryRepository : BaseRepository<StudyCategory>, IStudyCategoryRepository
    {
        public StudyCategoryRepository(ApplicationContext dbContext) : base(dbContext)
        {
            DbContext = dbContext;
        }

        public ApplicationContext DbContext { get; }
    }
}
