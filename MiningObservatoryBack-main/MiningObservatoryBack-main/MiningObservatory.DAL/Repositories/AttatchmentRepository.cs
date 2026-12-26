using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;


namespace MiningObservatory.DAL.Repositories
{
    public class AttatchmentRepository : BaseRepository<StudyAttachment>, IStudyAttachmentRepository
    {
        public AttatchmentRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }
        public async Task RemoveRangeAttatchments(List<int> ids)
        {
            await _dbContext.StudyAttachment.Where(a => ids.Contains(a.Id))
             .ExecuteDeleteAsync();
        }
    }
}
