using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Helpers;
using MiningObservatory.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public class SaveFileService : ISaveFileService
    {
        public SaveFileService(IHostingEnvironment HostingEnvironment)
        {
            _hostingEnvironment = HostingEnvironment;
        }
        public IHostingEnvironment _hostingEnvironment { get; }
        //public string SaveFile(IFormFile file, UploadFolder type)
        //{
        //    string uniqeFileName = "";

        //    if (file != null)
        //    {
        //        string uploadFolder = Path.Combine(_hostingEnvironment.WebRootPath, HelperFile.GetFolderPath(type));
        //        uniqeFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
        //        string imagePath = Path.Combine(uploadFolder, uniqeFileName);

        //        // Ensure the FileStream is properly disposed of
        //        using (var fileStream = new FileStream(imagePath, FileMode.Create))
        //        {
        //            file.CopyTo(fileStream);
        //        }
        //    }
        //    return uniqeFileName;

        //}
        public string SaveFile(IFormFile file, UploadFolder type)
        {
            string uniqueFileName = "";

            if (file != null)
            {
                string uploadFolder = Path.Combine(_hostingEnvironment.WebRootPath, HelperFile.GetFolderPath(type));

                // Extract the file extension
                string fileExtension = Path.GetExtension(file.FileName);

                // Get the original file name without the extension
                string originalFileName = Path.GetFileNameWithoutExtension(file.FileName);

                // Truncate the original file name if it's too long
                const int maxFileNameLength = 200; // Adjust this to account for GUID and extension length
                if (originalFileName.Length > maxFileNameLength)
                {
                    originalFileName = originalFileName.Substring(0, maxFileNameLength);
                }

                // Combine the truncated name with a GUID and the file extension
                uniqueFileName = $"{originalFileName}_{Guid.NewGuid()}{fileExtension}";

                string imagePath = Path.Combine(uploadFolder, uniqueFileName);

                // Ensure the FileStream is properly disposed of
                using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        private string GetMimeType(string fileName)
        {
            // Make Sure Microsoft.AspNetCore.StaticFiles Nuget Package is installed
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(fileName, out contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }
       
    }
}
