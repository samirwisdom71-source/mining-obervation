using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface IStudyAttachmentRepository : IAsyncRepository<StudyAttachment>
    {
        Task RemoveRangeAttatchments(List<int> ids);
    }
}
