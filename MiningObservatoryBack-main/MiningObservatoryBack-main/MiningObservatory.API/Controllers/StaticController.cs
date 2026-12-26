using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.DAL.Entities;
using System.Net.Http;

namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaticController : Controller
    {
        public StaticController(ISaveFileService saveFileService, IStaticService staticService, ICacheService cacheService)
        {
            _saveFileService = saveFileService;
            _staticService = staticService;
            _cacheService = cacheService;
        }
        private readonly string _imageDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "news");
        private readonly string _imageMineralDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "minerals");
        private readonly string _imageStudiesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "study");
        private readonly string _imageCompanyDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "company");
        private readonly string _imageInvestMentDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "investmentOpportunities");

        public ISaveFileService _saveFileService { get; }
        public IStaticService _staticService { get; }
        public ICacheService _cacheService { get; }

        [HttpGet("news")]
        public async Task<IActionResult> DownloadNewsImage(string imageName)
        {

            // Check if the image name is provided
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("Image name is required.");
            }

            // Combine the directory path with the image file name
            var imagePath = Path.Combine(_imageDirectory, imageName);

            // Check if the file exists
            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("Image not found.");
            }

            // Get the file extension
            var fileExtension = Path.GetExtension(imagePath).ToLower();

            // Determine the MIME type based on the file extension
            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream" // Default MIME type
            };

            // Read the image bytes
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // Return the image as a file download
            return File(imageBytes, mimeType, imageName);
        }


        [HttpGet("company")]
        public async Task<IActionResult> DownloadCompanyImage(string imageName)
        {

            // Check if the image name is provided
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("Image name is required.");
            }

            // Combine the directory path with the image file name
            var imagePath = Path.Combine(_imageCompanyDirectory, imageName);

            // Check if the file exists
            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("Image not found.");
            }

            // Get the file extension
            var fileExtension = Path.GetExtension(imagePath).ToLower();

            // Determine the MIME type based on the file extension
            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream" // Default MIME type
            };

            // Read the image bytes
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // Return the image as a file download
            return File(imageBytes, mimeType, imageName);
        }


        [HttpGet("studies")]
        public async Task<IActionResult> DownloadStudyImage(string imageName)
        {

            // Check if the image name is provided
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("Image name is required.");
            }
            if (string.IsNullOrWhiteSpace(imageName) || imageName == "undefined")
            {
                return BadRequest("Invalid image name.");
            }
            // Combine the directory path with the image file name
            var imagePath = Path.Combine(_imageStudiesDirectory, imageName);

            // Check if the file exists
            if (!System.IO.File.Exists(imagePath) )
            {
                return NotFound("Image not found.");
            }

            // Get the file extension
            var fileExtension = Path.GetExtension(imagePath).ToLower();

            // Determine the MIME type based on the file extension
            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream" // Default MIME type
            };

            // Read the image bytes
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // Return the image as a file download
            return File(imageBytes, mimeType, imageName);
        }
        [HttpGet("maps")]
        public async Task<IActionResult> DownloadMapImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("اسم الصورة مطلوب.");
            }

            // مسار مجلد صور الخرائط - تأكد أنك عرّفته بشكل صحيح
            var mapsImagesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "maps");

            // دمج المسار مع اسم الصورة
            var imagePath = Path.Combine(mapsImagesDirectory, imageName);

            // التحقق هل الصورة موجودة أم لا
            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("لم يتم العثور على الصورة المطلوبة.");
            }

            // معرفة نوع الملف بناءً على الإمتداد
            var fileExtension = Path.GetExtension(imagePath).ToLowerInvariant();

            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".tiff" => "image/tiff",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            };

            // قراءة بيانات الصورة
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // إعادة الصورة كملف قابل للتحميل
            return File(imageBytes, mimeType, imageName);
        }


        [HttpGet("minerals")]
        public async Task<IActionResult> DownloadMineralImage(string imageName)
        {

            // Check if the image name is provided
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("Image name is required.");
            }

            // Combine the directory path with the image file name
            var imagePath = Path.Combine(_imageMineralDirectory, imageName);

            // Check if the file exists
            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("Image not found.");
            }

            // Get the file extension
            var fileExtension = Path.GetExtension(imagePath).ToLower();

            // Determine the MIME type based on the file extension
            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream" // Default MIME type
            };

            // Read the image bytes
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // Return the image as a file download
            return File(imageBytes, mimeType, imageName);
        }
          [HttpGet("investmentOpportunities")]
        public async Task<IActionResult> DownloadInvestmentOpportunities(string imageName)
        {

            // Check if the image name is provided
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("Image name is required.");
            }

            // Combine the directory path with the image file name
            var imagePath = Path.Combine(_imageInvestMentDirectory, imageName);

            // Check if the file exists
            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("Image not found.");
            }

            // Get the file extension
            var fileExtension = Path.GetExtension(imagePath).ToLower();

            // Determine the MIME type based on the file extension
            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream" // Default MIME type
            };

            // Read the image bytes
            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            // Return the image as a file download
            return File(imageBytes, mimeType, imageName);
        }






        [HttpGet("attachments/download")]
        public IActionResult DownloadStudyAttachment(string fileName, bool inline = false)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return BadRequest("اسم الملف مطلوب.");
            }

            // Reject any path segments to prevent directory traversal.
            var safeFileName = Path.GetFileName(fileName);
            if (!string.Equals(safeFileName, fileName, StringComparison.Ordinal) || safeFileName.Contains(".."))
            {
                return BadRequest("اسم الملف غير صالح.");
            }

            // Full path to the folder where attachments are stored
            var attachmentsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "studyFiles");

            // Combine the path with the filename
            var filePath = Path.Combine(attachmentsDirectory, safeFileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("لم يتم العثور على الملف المطلوب.");
            }

            // Determine MIME type
            var fileExtension = Path.GetExtension(filePath).ToLowerInvariant();

            var mimeType = fileExtension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".gif" => "image/gif",
                ".txt" => "text/plain",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };

            // Stream from disk instead of buffering the full file in memory (large PDFs).
            var stream = System.IO.File.OpenRead(filePath);

            // Inline is only honored for browser-viewable types so the embedded PDF/image
            // viewer works; everything else always downloads as an attachment.
            var canInline = mimeType == "application/pdf" || mimeType.StartsWith("image/");
            if (inline && canInline)
            {
                return File(stream, mimeType, enableRangeProcessing: true);
            }

            return File(stream, mimeType, safeFileName, enableRangeProcessing: true);
        }
















        [HttpPost]
        [Route("UploadHeroSectionVid")]
        public async Task<IActionResult> UploadHeroSectionVid(IFormFile videoFile)
        {
            
            if (videoFile == null || videoFile.Length == 0)
            {
                return BadRequest("No video file was provided or the file is empty.");
            }

            try
            {
                // Define the folder path
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/HeroSection");

                // Ensure the uploads directory exists
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Define the fixed file name
                var fileName = "HeroSectionVid" + Path.GetExtension(videoFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Delete any existing file with the same name
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                // Save the new video file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await videoFile.CopyToAsync(stream);
                }

                // Return the URL of the uploaded video
                var videoUrl = $"/uploads/HeroSection/{fileName}";
                return Ok(new { Url = videoUrl });
            }
            catch (Exception ex)
            {
                // Handle and log the error
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("DownloadHeroSectionVid")]
        public IActionResult DownloadHeroSectionVid()
        {
            try
            {
                // Define the file path
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/HeroSection");
                var filePath = Path.Combine(uploadsFolder, "HeroSectionVid.mp4");

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("The video file does not exist.");
                }

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                var mimeType = "video/mp4";
                var fileName = "HeroSectionVid.mp4";

                Response.Headers.ContentDisposition = $"inline; filename=\"{fileName}\"";
                return File(fileBytes, mimeType, enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("user-profile")]
        public async Task<IActionResult> DownloadUserProfileImage([FromQuery] string imageName)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/user");
            if (string.IsNullOrEmpty(imageName))
            {
                return BadRequest("اسم الصورة مطلوب.");
            }

            var imagePath = Path.Combine(uploadsFolder, imageName);

            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound("لم يتم العثور على الصورة.");
            }

            var fileExtension = Path.GetExtension(imagePath).ToLowerInvariant();

            var mimeType = fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };

            var imageBytes = await System.IO.File.ReadAllBytesAsync(imagePath);

            return File(imageBytes, mimeType, imageName);
        }


        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                _ => "application/octet-stream", // Default for unknown types
            };
        }


        [HttpPut("UpdatePageHeader")]
        public async Task<ActionResult<ApiResponse<PageHeader>>> UpdatePageHeader(PageHeaderDto pageHeaderDto)
        {
            return Ok(await _staticService.UpdatePageHeaderAsync(pageHeaderDto));

        } 
        
        [HttpGet("pageHeader/{pageId}")]
        public async Task<ActionResult<ApiResponse<PageHeader>>> GetPageHeader(string pageId)
        {
            var rslt = await _staticService.GetPageHeaderAsync(pageId);
            return Ok(rslt);
        }    
        
        [HttpGet("pageHeaderUI/{pageId}")]
        public async Task<ActionResult<ApiResponse<PageHeaderDTOUI>>> GetPageHeaderUI(string pageId)
        {
            var rslt = await _staticService.GetPageHeaderUiAsync(pageId);
            return Ok(rslt);
        }

    }
}
