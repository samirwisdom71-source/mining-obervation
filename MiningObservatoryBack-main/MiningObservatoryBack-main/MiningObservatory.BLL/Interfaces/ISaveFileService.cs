using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.Enums;
using System.Threading;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface ISaveFileService
    {
        string SaveFile(IFormFile file, UploadFolder type);
        Task<string> SaveFileAsync(IFormFile file, UploadFolder type, CancellationToken cancellationToken = default);
    }
}
