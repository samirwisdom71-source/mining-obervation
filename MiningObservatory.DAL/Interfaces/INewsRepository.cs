using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface INewsRepository:IAsyncRepository<News>
    {
        Task ToggleNewsVisibilityAsync(int id, bool status);
        Task<IEnumerable<News>> GetLatestNewsAsync();
        Task<PagedEntityResponseDto<News>> GetApprovedNewsAsync(int page, int size);
    }
}
