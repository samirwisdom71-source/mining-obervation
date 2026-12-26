using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Helpers;
using MiningObservatory.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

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
        public string SaveFile(IFormFile file, UploadFolder type) =>
            SaveFileAsync(file, type).GetAwaiter().GetResult();

        public async Task<string> SaveFileAsync(IFormFile file, UploadFolder type, CancellationToken cancellationToken = default)
        {
            string uniqueFileName = "";

            if (file != null)
            {
                string uploadFolder = Path.Combine(_hostingEnvironment.WebRootPath, HelperFile.GetFolderPath(type));

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string fileExtension = Path.GetExtension(file.FileName);

                string originalFileName = Path.GetFileNameWithoutExtension(file.FileName) ?? "";
                if (!string.IsNullOrEmpty(originalFileName))
                {
                    var invalid = Path.GetInvalidFileNameChars();
                    foreach (var c in invalid)
                        originalFileName = originalFileName.Replace(c, '_');
                    originalFileName = originalFileName.Replace(' ', '_');
                }
                if (originalFileName.Length > 200)
                    originalFileName = originalFileName.Substring(0, 200);

                uniqueFileName = string.IsNullOrEmpty(originalFileName)
                    ? $"{Guid.NewGuid()}{fileExtension}"
                    : $"{originalFileName}_{Guid.NewGuid()}{fileExtension}";

                string imagePath = Path.Combine(uploadFolder, uniqueFileName);

                await using (var fileStream = new FileStream(imagePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream, cancellationToken);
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
