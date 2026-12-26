using AutoMapper;
using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.BLL.Validators.Minerals;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using Algolia.Search.Clients;
using Microsoft.Extensions.Options;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using MiningObservatory.DAL.Models.MineralUi;


namespace MiningObservatory.BLL.Services
{
    public class MineralsService : IMineralsService
    {
        public MineralsService(
            IMineralsRepository mineralsRepository,
            IMapper mapper,
            ISaveFileService saveFileService,
            IConfiguration Configuration,
            IOptions<AlgoliaConfigCustom> options,
            IHttpContextAccessor httpContextAccessor

            )
        {
            _mineralsRepository = mineralsRepository;
            _mapper = mapper;
            _saveFileService = saveFileService;
            _configuration = Configuration;
            _httpContextAccessor = httpContextAccessor;
            _algoliaConfig = options.Value;
            // initiate client and index

        }

        public IMineralsRepository _mineralsRepository { get; }
        public IMapper _mapper { get; }
        public ISaveFileService _saveFileService { get; }
        public IConfiguration _configuration { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }
        public AlgoliaConfigCustom _algoliaConfig { get; }

        public async Task<Mineral> AddMineralsAsync(MineralsDto mineralDto)
        {
            var validators = new AddMineralValidator();

            var validationresult = await validators.ValidateAsync(mineralDto);
            var errorMessages = new List<string>();

            if (validationresult.Errors.Count > 0)
            {
                foreach (var error in validationresult.Errors)
                {
                    errorMessages.Add(error.ErrorMessage);
                }
                throw new BadRequestException(string.Join(", ", errorMessages));
            }
            var mineralTobAdded = new Mineral();
            var industresEntites = mineralDto.Industries.Select(x => new MineralsIndustries()
            {
                Title = x.Title,
                TitleEn=x.TitleEn,
                IndustryImage = _saveFileService.SaveFile(x.IndustryImage, UploadFolder.minerals)
            }).ToList();

            var mainImage = _saveFileService.SaveFile(mineralDto.MineralsImage, UploadFolder.minerals);

            mineralTobAdded.Name = mineralDto.Name;
            mineralTobAdded.NameEn = mineralDto.NameEn;
            mineralTobAdded.Description = mineralDto.Description;
            mineralTobAdded.DescriptionEn = mineralDto.DescriptionEn;
            mineralTobAdded.MineralsImage = mainImage;
            mineralTobAdded.Industries = industresEntites;
            mineralTobAdded.Properties = _mapper.Map<List<MineralsProprty>>(mineralDto.Properties);

            var toBeReturned = await _mineralsRepository.AddAsync(mineralTobAdded);
            var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
            var client = new SearchClient(config);
            try
            {

                //"mining_observatory_data_index"
                var response = await client.SaveObjectAsync(_algoliaConfig.Index, new AlgoliaRecord
                {
                    ObjectID = toBeReturned.Id.ToString() + "material",
                    Title = toBeReturned.Name,
                    TitleEn = toBeReturned.NameEn,
                    ContentEn = toBeReturned.DescriptionEn,
                    Content = toBeReturned.Description,
                    Route = $"/materials-details/{toBeReturned.Id}",
                    TertiaryText = "مادة",
                    TertiaryTextEn = "material",
                    ImageURL = _configuration["ApiUrl"] + $"Static/minerals?imageName={toBeReturned.MineralsImage}"
                });
                // Wait until indexing is done

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }


            return toBeReturned;


        }

        public async Task DeleteMineralsAsync(int id)
        {
            var entityToBeDeleted = await _mineralsRepository.GetByIdAsync(id);
            if (entityToBeDeleted is null)
            {
                throw new NotFoundException(nameof(entityToBeDeleted), id);
            }
            await _mineralsRepository.DeleteAsync(entityToBeDeleted);

            var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
            var client = new SearchClient(config);

            try
            {
                // Use the same ObjectID that was used during the SaveObjectAsync operation
                string objectID = entityToBeDeleted.Id.ToString() + "material";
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
        public Task<IEnumerable<MineralsDto>> GetMineralsAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedEntityResponseDto<Mineral>> GetPagedMineralsAsync(int pageNumber, int pageSize)
        {
        
            var res = await _mineralsRepository.GetPagedReponseAsync(pageNumber, pageSize);
            return res;
        }
        
        public async Task<PagedEntityResponseDto<MineralsUiDto>> GetPagedMineralsForLangAsync(int pageNumber, int pageSize)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString()??"ar";
            var reslt = new PagedEntityResponseDto<MineralsUiDto>();

            var res = await _mineralsRepository.GetPagedReponseAsync(pageNumber, pageSize);
            reslt.NoRecords = res.NoRecords;
            reslt.TotalRecords = res.TotalRecords;
            reslt.TotalPages = res.TotalPages;
            reslt.PageSize = res.PageSize;

            reslt.data = res.data.Select(x => new MineralsUiDto
            {
                Id = x.Id,
                Name = lang == "ar" ? x.Name : x.NameEn,
                Description = lang == "ar" ? x.Description : x.DescriptionEn,
                MineralsImage = x.MineralsImage
            }).ToList();
            return reslt;
        }

        public async Task UpdateMineralsAsync(MineralsUpdateDto mineral)
        {
            var entityToBeUpdated = await _mineralsRepository.GetMineralTree(mineral.Id);
            if (entityToBeUpdated is null)
            {
                throw new NotFoundException(nameof(entityToBeUpdated), mineral.Id);
            }

            if (mineral.MineralsImage is not null)
            {

                var path = _saveFileService.SaveFile(mineral.MineralsImage, UploadFolder.minerals);

                entityToBeUpdated.MineralsImage = path;
            }

            // Update main properties
            entityToBeUpdated.Name = mineral.Name;
            entityToBeUpdated.NameEn = mineral.NameEn;
            entityToBeUpdated.Description = mineral.Description;
            entityToBeUpdated.DescriptionEn = mineral.DescriptionEn;

            // Update Properties
            if (mineral.Properties != null)
            {
                var existingPropertyIds = entityToBeUpdated.Properties.Select(p => p.Id).ToList();

                // Update existing properties
                foreach (var propertyDto in mineral.Properties.Where(p => existingPropertyIds.Contains(p.Id)))
                {
                    var property = entityToBeUpdated.Properties.First(p => p.Id == propertyDto.Id);
                    property.Title = propertyDto.Title;
                    property.TitleEn = propertyDto.TitleEn;
                    property.Description = propertyDto.Description;
                    property.DescriptionEn = propertyDto.DescriptionEn;
                }

                // Add new properties
                foreach (var newPropertyDto in mineral.Properties.Where(p => !existingPropertyIds.Contains(p.Id)))
                {
                    entityToBeUpdated.Properties.Add(new MineralsProprty
                    {
                        Title = newPropertyDto.Title,
                        TitleEn = newPropertyDto.TitleEn,
                        Description = newPropertyDto.Description,
                        DescriptionEn = newPropertyDto.DescriptionEn,
                    });
                }

                // Remove properties not in the client list
                var propertyIdsToRemove = existingPropertyIds.Except(mineral.Properties.Select(p => p.Id)).ToList();
                entityToBeUpdated.Properties.RemoveAll(p => propertyIdsToRemove.Contains(p.Id));
            }

            // Update Industries
            if (mineral.Industries != null)
            {
                var existingIndustryIds = entityToBeUpdated.Industries.Select(i => i.Id).ToList();

                // Update existing industries or add new ones
                foreach (var industryDto in mineral.Industries)
                {
                    // Determine the correct image path
                    string imagePath = string.IsNullOrEmpty(industryDto.IndustryImagePath) && industryDto.IndustryImage != null
                        ? _saveFileService.SaveFile(industryDto.IndustryImage, UploadFolder.minerals)
                        : industryDto.IndustryImagePath;

                    if (existingIndustryIds.Contains(industryDto.Id))
                    {
                        // Update existing industry
                        var existingIndustry = entityToBeUpdated.Industries.First(i => i.Id == industryDto.Id);
                        existingIndustry.Title = industryDto.Title;
                        existingIndustry.TitleEn = industryDto.TitleEn;
                        existingIndustry.IndustryImage = imagePath;
                    }
                    else
                    {
                        // Add new industry
                        entityToBeUpdated.Industries.Add(new MineralsIndustries
                        {
                            Title = industryDto.Title,
                            TitleEn = industryDto.TitleEn,
                            IndustryImage = imagePath
                        });
                    }
                }

                // Remove industries not in the client list
                var industryIdsToRemove = existingIndustryIds.Except(mineral.Industries.Select(i => i.Id)).ToList();
                entityToBeUpdated.Industries.RemoveAll(i => industryIdsToRemove.Contains(i.Id));
                var config = new SearchConfig(_algoliaConfig.AppId, _algoliaConfig.WriteAPIKey);
                var client = new SearchClient(config);
                try
                {
                    //"mining_observatory_data_index"
                    var response = await client.SaveObjectAsync(_algoliaConfig.Index, new AlgoliaRecord
                    {
                        ObjectID = entityToBeUpdated.Id.ToString() + "material",
                        Title = entityToBeUpdated.Name,
                        TitleEn = entityToBeUpdated.NameEn,
                        Content = entityToBeUpdated.Description,
                        ContentEn = entityToBeUpdated.DescriptionEn,
                        Route = $"materials-details/{entityToBeUpdated.Id}",
                        TertiaryText = "مادة",
                        TertiaryTextEn = "material",
                        ImageURL = _configuration["ApiUrl"] + $"Static/minerals?imageName={entityToBeUpdated.MineralsImage}"
                    });
                    // Wait until indexing is done

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            // Save changes
            await _mineralsRepository.UpdateAsync(entityToBeUpdated);
        }

        public async Task<ApiResponse<MineralsUiDto>> GetMineralTreeForLang(int id)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var mineral = await _mineralsRepository.GetMineralTreeForLang(id, lang);

            if (mineral is null)
            {
                // Enhanced exception message for clarity
                throw new NotFoundException($"لم يتم العثور على مادة بالمعرف {id}", id);
            }
            return new ApiResponse<MineralsUiDto>(mineral);
        }


        public async Task<ApiResponse<MineralsResponseDto>> GetMineralTree(int id)
        {
            var mineral = await _mineralsRepository.GetMineralTree(id);
            if (mineral is null)
            {
                throw new NotFoundException("لم يتم العثور علي ماده ب ", id);
            }
            var industries = _mapper.Map<List<MineralsIndustriesResponseDto>>(mineral.Industries);
            var properties = _mapper.Map<List<MineralsProprtyDto>>(mineral.Properties);
            var dto = new MineralsResponseDto();
            dto.Id = id;
            dto.Name = mineral.Name;
            dto.NameEn = mineral.NameEn;
            dto.Description = mineral.Description;
            dto.DescriptionEn = mineral.DescriptionEn;
            dto.MineralsImage = mineral.MineralsImage;
            dto.Industries = industries;
            dto.Properties = properties;

            return new ApiResponse<MineralsResponseDto>(dto);
        }
    }
}
