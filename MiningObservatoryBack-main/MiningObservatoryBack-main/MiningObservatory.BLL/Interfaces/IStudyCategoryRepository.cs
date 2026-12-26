using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface IStudyCategoryService : ICrudService<StudyCategory>
    {

        Task UpdateAsync(StudyCategoryUpdateDto dto);
    }
}
