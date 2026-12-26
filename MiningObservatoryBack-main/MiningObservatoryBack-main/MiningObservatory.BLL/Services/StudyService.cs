using Algolia.Search.Clients;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;


namespace MiningObservatory.BLL.Services
{
    public class StudyService : IStudyService
    {
        public StudyService(IStudyRepository studyRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor, IOptions<AlgoliaConfigCustom> options)
        {
            _studyRepository = studyRepository;
            _httpContextAccessor = httpContextAccessor;
            _algoliaConfig = options.Value;

        }

        public IStudyRepository _studyRepository { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }
        public AlgoliaConfigCustom _algoliaConfig { get; }

        public async Task<Study> CreateAsync(Study entity)
        {
            var entityToreturn = await _studyRepository.AddAsync(entity);
            var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
            var client = new SearchClient(config);

            try
            {

                //"mining_observatory_data_index"
                var response = await client.SaveObjectAsync(_algoliaConfig.Index, new AlgoliaRecord
                {
                    ObjectID = entityToreturn.Id.ToString() + "study",
                    Title = entityToreturn.StudyName,
                    TitleEn = entityToreturn.StudyNameEn,
                    Content = entity.StudyName,
                    ContentEn = entity.StudyName,
                    Route = $"studies-research/{entityToreturn.CategoryId}/details/{entityToreturn.Id}",
                    TertiaryText = "دراسة",
                    TertiaryTextEn = "Study",
                    ImageURL = ""
                });
                // Wait until indexing is done

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return entityToreturn;



        }

        public async Task DeleteAsync(int id)
        {
            var entityTobeDeleted = await _studyRepository.GetByIdAsync(id);
            if (entityTobeDeleted is null)
            {
                throw new NotFoundException(nameof(entityTobeDeleted), id);
            }
            await _studyRepository.DeleteAsync(entityTobeDeleted);
            var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
            var client = new SearchClient(config);

            try
            {
                // Use the same ObjectID that was used during the SaveObjectAsync operation
                string objectID = entityTobeDeleted.Id.ToString() + "study";
                // Perform the delete operation
                var deleteResponse = await client.DeleteObjectAsync(_algoliaConfig.Index, objectID);

                // Check the response (optional)
                Console.WriteLine($"Object with ID {objectID} removed from Algolia.");
            }
            catch (Exception ex)
            {
                // Handle errors
                Console.WriteLine($"Error removing object from Algolia: {ex.Message}");
            }

        }

        public async Task<PagedEntityResponseDto<StudyResponseDTOUI>> GetApprovedStudyAsync(int page, int size)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var res = await _studyRepository.GetApprovedStudyAsync(page, size);
            var reslt = new PagedEntityResponseDto<StudyResponseDTOUI>();
            reslt.NoRecords = res.NoRecords;
            reslt.TotalRecords = res.TotalRecords;
            reslt.Page = page;
            reslt.PageSize = size;
            reslt.data = res.data.Select(study => new StudyResponseDTOUI()
            {
                Id = study.Id,
                StudyName = lang == "ar" ? study.StudyName : study.StudyNameEn,
                Body = lang == "ar" ? study.Body : study.BodyEn,
                ImagePath = study.ImagePath,
                CoverImagePath=study.CoverImagePath,
                PublishDate = study.PublishDate,
                Category = new StudyCategoryListDto()
                {
                    // Localized category fields; id must be the category id, not the study id.
                    Description = lang == "ar" ? study.Category.Description : (study.Category.DescriptionEn ?? study.Category.Description),
                    Name = lang == "ar" ? study.Category.Name : (study.Category.NameEn ?? study.Category.Name),
                    Image = study.Category.Image,
                    id = study.Category.Id,
                }

            }).ToList();
            return reslt;

        }

        public async Task<PagedEntityResponseDto<Study>> GetPagedStudiesAsync(int pageNumber, int pageSize)
        {
            var res = await _studyRepository.GetPagedStudyWithCategorReponseAsync(pageNumber, pageSize);
            return res;
        }

        public async Task<PagedEntityResponseDto<Study>> GetPagedStudiesForCategoryAsync(int CategoryId, int pageNumber, int pageSize)
        {
            var res = await _studyRepository.GetPagedStudyForCategoryAsync(CategoryId, pageNumber, pageSize);
            return res;
        }

        public Task<IEnumerable<Study>> ReadAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Study> ReadAsync(int id)
        {
            var study = await _studyRepository.GetByIdWithCategoryAsync(id);
            if (study is null)
            {
                throw new NotFoundException("لم يتم العثور علي الدراسة", id);
            }
            return study;
        }
        public async Task<StudyResponseDTOUI> ReadAsyncUIFroLang(int id)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var study = await _studyRepository.GetByIdWithCategoryAsync(id);
            if (study is null)
            {
                throw new NotFoundException("لم يتم العثور علي الدراسة", id);
            }
            if (!study.IsApproved)
            {
                throw new NotFoundException("لم يتم العثور علي الدراسة", id);
            }
            var rslt = new StudyResponseDTOUI()
            {
                Id = id,
                StudyName = lang == "ar" ? study.StudyName : study.StudyNameEn,
                Body = lang == "ar" ? study.Body : study.BodyEn,
                ImagePath = study.ImagePath,
                PublishDate = study.PublishDate,
                CoverImagePath=study.CoverImagePath,
                Category = new StudyCategoryListDto()
                {
                    // Localized category fields; id must be the category id, not the study id.
                    Description = lang == "ar" ? study.Category.Description : (study.Category.DescriptionEn ?? study.Category.Description),
                    Name = lang == "ar" ? study.Category.Name : (study.Category.NameEn ?? study.Category.Name),
                    Image = study.Category.Image,
                    id = study.Category.Id,
                },
                Attachments = study.Attachments?.Select(a => new StudyAttachmentUIDto
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    FilePath = a.FilePath,
                    Description = a.Description,
                    ContentType = a.ContentType,
                    FileSizeBytes = a.FileSizeBytes,
                    PublicationStatus = a.PublicationStatus,
                    Visible = a.Visible,
                    RequiresPdfConversion = a.RequiresPdfConversion,
                    PublishedPdfPath = a.PublishedPdfPath
                }).ToList() ?? new List<StudyAttachmentUIDto>()
            };
            return rslt;
        }

        public async Task ToggleStudyVisibilityAsync(int id, bool status)
        {
            await _studyRepository.ToggleStudyVisibilityAsync(id, status);
        }

        public async Task UpdateAsync(Study entity)
        {
            await _studyRepository.UpdateAsync(entity);
            var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
            var client = new SearchClient(config);

            try
            {

                //"mining_observatory_data_index"
                var response = await client.SaveObjectAsync(_algoliaConfig.Index, new AlgoliaRecord
                {
                    ObjectID = entity.Id.ToString() + "study",
                    Title = entity.StudyName,
                    TitleEn = entity.StudyNameEn,
                    Content = entity.StudyName,
                    ContentEn = entity.StudyNameEn,
                    Route = $"studies-research/{entity.CategoryId}/details/{entity.Id}",
                    TertiaryText = "دراسة",
                    TertiaryTextEn = "Study",
                    ImageURL = ""
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

    }
}
