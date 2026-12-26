using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface ISaveFileService
    {
        public string SaveFile(IFormFile file, UploadFolder type);

    }
}
