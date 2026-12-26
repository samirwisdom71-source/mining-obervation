using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;

namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyController : ControllerBase
    {

        public StudyController(IStudyAttachmentRepository studyAttachmentRepository, IStudyService studyService, IStudyCategoryService studyCategoryService, IMapper mapper, ISaveFileService saveFileService)
        {
            _studyAttachmentRepository = studyAttachmentRepository;
            _studyService = studyService;
            _studyCategoryService = studyCategoryService;
            _mapper = mapper;
            _saveFileService = saveFileService;
        }

        public IStudyAttachmentRepository _studyAttachmentRepository { get; }
        public IStudyService _studyService { get; }
        public IStudyCategoryService _studyCategoryService { get; }
        public IMapper _mapper { get; }
        public ISaveFileService _saveFileService { get; }




        [HttpGet("Studies")]
        public async Task<IActionResult> Study(int pageNumber = 1, int pageSize = 10)
        {
            var study = await _studyService.GetPagedStudiesAsync(pageNumber, pageSize);

            return Ok(new { data = _mapper.Map<List<StudyResponseDTO>>(study.data), PageSize = study.PageSize, TotalPages = study.TotalPages, TotalRecords = study.TotalRecords, Page = study.Page });
        }
        [HttpGet("ApprovedStudies")]
        public async Task<IActionResult> GetApprovedStudies(int pageNumber = 1, int pageSize = 10)
        {
            var study = await _studyService.GetApprovedStudyAsync(pageNumber, pageSize);

            return Ok(new { data = study.data, PageSize = study.PageSize, TotalPages = study.TotalPages, TotalRecords = study.TotalRecords, Page = study.Page });
        }

        [HttpGet("Studies/{CategoryId}")]
        public async Task<IActionResult> Study(int CategoryId, int pageNumber = 1, int pageSize = 10)
        {
            var study = await _studyService.GetPagedStudiesForCategoryAsync(CategoryId, pageNumber, pageSize);

            return Ok(new { data = _mapper.Map<List<StudyResponseDTO>>(study.data), PageSize = study.PageSize, TotalPages = study.TotalPages, TotalRecords = study.TotalRecords, Page = study.Page });
        }

        [HttpGet("StudyDetails/{id}")]
        public async Task<IActionResult> StudyDetails(int id)
        {
            return Ok(_mapper.Map<StudyResponseDTO>(await _studyService.ReadAsync(id)));
        }

        [HttpGet("StudyDetailsUI/{id}")]
        public async Task<IActionResult> StudyDetailsUI(int id)
        {
            return Ok(await _studyService.ReadAsyncUIFroLang(id));
        }

        [HttpPost("AddStudy")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> AddStudy([FromForm] StudyDto studyDto)
        {
            // Save the image
            var imagePath = _saveFileService.SaveFile(studyDto.Image, UploadFolder.study);
            var coverImagePath = _saveFileService.SaveFile(studyDto.CoverImage, UploadFolder.study);

            // Manually map StudyDto to Study entity
            var studyEntity = new Study
            {
                StudyName = studyDto.StudyName,
                StudyNameEn = studyDto.StudyNameEn,
                Body = studyDto.Body,
                BodyEn = studyDto.BodyEn,
                CategoryId = studyDto.CategoryId,
                PublishDate = studyDto.PublishDate,
                IsActive = studyDto.IsActive,
                ImagePath = imagePath,
                CoverImagePath = coverImagePath,
                IsApproved = false,
                Attachments = new List<StudyAttachment>()
            };

            // Process attachments
            if (studyDto.Attachments != null)
            {
                foreach (var attachmentDto in studyDto.Attachments)
                {
                    if (attachmentDto.File != null)
                    {
                        var filePath = _saveFileService.SaveFile(attachmentDto.File, UploadFolder.studyFiles);

                        studyEntity.Attachments.Add(new StudyAttachment
                        {
                            FileName = attachmentDto.File.FileName,
                            FilePath = filePath,
                            Description = attachmentDto.Description,
                            IsApproved = true
                        });
                    }
                }
            }

            var result = await _studyService.CreateAsync(studyEntity);
            return Ok(result);
        }

        [HttpPut("UpdateStudy")]
        public async Task<IActionResult> UpdateStudy([FromForm] StudyUpdateDto dto)
        {
            if (string.IsNullOrEmpty(dto.ImagePath) && dto.Image is null)
            {
                return BadRequest(new ApiResponse<StudyDto>(
                    new BadRequestException("يرجى إضافة صورة للدراسة")));
            }
            if (string.IsNullOrEmpty(dto.CoverImagePath) && dto.CoverImage is null) {

                return BadRequest(new ApiResponse<StudyDto>(
                        new BadRequestException("يرجى إضافة غلاف للدراسة")));
            }


                var deletedIds = dto.DeletedAttachmentIds?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();


            // 🟢 جلب الكيان من قاعدة البيانات
            var study = await _studyService.ReadAsync(dto.Id);
            if (study == null)
                return NotFound();

            // 🟢 تحديث الحقول
            study.StudyName = dto.StudyName;
            study.StudyNameEn = dto.StudyNameEn;
            study.Body = dto.Body;
            study.BodyEn = dto.BodyEn;
            study.CategoryId = dto.CategoryId;
            study.PublishDate = dto.PublishDate;

            // 🟢 تحديث الصورة
            if (string.IsNullOrEmpty(dto.ImagePath) && dto.Image != null)
            {
                var imagePath = _saveFileService.SaveFile(dto.Image, UploadFolder.study);
                study.ImagePath = imagePath;
            }
            if (string.IsNullOrEmpty(dto.CoverImagePath) && dto.CoverImage != null)
            {
                var coverImagePath = _saveFileService.SaveFile(dto.CoverImage, UploadFolder.study);
                study.CoverImagePath = coverImagePath;

            }
                // 🟠 تحديث أوصاف المرفقات القديمة
                foreach (var existing in dto.ExistingAttachments)
            {
                var attachment = study.Attachments.FirstOrDefault(a => a.Id == existing.Id);
                if (attachment != null)
                {
                    attachment.Description = existing.Description;
                }
            }

            // 🔴 حذف المرفقات القديمة
            // 🔴 حذف المرفقات من كيان الدراسة مباشرة
            if (deletedIds != null && deletedIds.Any())
            {
               await _studyAttachmentRepository.RemoveRangeAttatchments(deletedIds);

            }

            // 🟢 إضافة مرفقات جديدة
            if (dto.Attachments != null && dto.Attachments.Any())
            {
                foreach (var attachmentDto in dto.Attachments)
                {
                    var path = _saveFileService.SaveFile(attachmentDto.File, UploadFolder.studyFiles);

                    study.Attachments.Add(new StudyAttachment
                    {
                        FileName = attachmentDto.File.FileName,
                        FilePath = path,
                        Description = attachmentDto.Description
                    });
                }
            }


            await _studyService.UpdateAsync(study);
            return Ok();
        }




        [HttpDelete("DeleteStudy/{StudyId}")]
        public async Task<IActionResult> DeleteStudy(int StudyId)
        {
            await _studyService.DeleteAsync(StudyId);
            return Ok();
        }























        [HttpPost("StudyCategory")]
        public async Task<IActionResult> StudyCategory(StudyCategoryDto studyCategoryDto)
        {
            var imgePath = _saveFileService.SaveFile(studyCategoryDto.Image, UploadFolder.study);
            var entityTobAdded = _mapper.Map<StudyCategory>(studyCategoryDto);
            entityTobAdded.Image = imgePath;
            return Ok(await _studyCategoryService.CreateAsync(entityTobAdded));
        }

        [HttpPut("StudyCategory")]
        public async Task<IActionResult> UpdateStudyCategory(StudyCategoryUpdateDto studyCategoryDto)
        {
            await _studyCategoryService.UpdateAsync(studyCategoryDto);
            return Ok();
        }

        [HttpGet("StudyCategory")]
        public async Task<IActionResult> StudyCategory()
        {
            var all = await _studyCategoryService.ReadAllAsync();
            return Ok(all);
        }


        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteStudyCategory(int id)
        {
            await _studyCategoryService.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("Category/{id}")]
        public async Task<IActionResult> GetStudyCategory(int id)
        {
            return Ok(await _studyCategoryService.ReadAsync(id));
        }



        [HttpPut("ToggleStudyVisibility/{id}")]
        public async Task<IActionResult> ToggleNewsVisibility(int id, bool status)
        {
            await _studyService.ToggleStudyVisibilityAsync(id, status);
            return Ok();
        }
    }
}
