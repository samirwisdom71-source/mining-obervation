using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.Section;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Models.Section;
namespace MiningObservatory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SectionController : Controller
    {
        public SectionController(ISectionService sectionService, IHttpContextAccessor httpContextAccessor, ICacheService cacheService)
        {
            _sectionService = sectionService;
            _httpContextAccessor = httpContextAccessor;
            _cacheService = cacheService;
        }

        public ISectionService _sectionService { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }
        public ICacheService _cacheService { get; }


        [HttpGet("section-data/{staticIdentifier}")]
        public async Task<ActionResult<SectionDataDto>> GetSectionData(string staticIdentifier)
        {
            var result = await _sectionService.GetSectionDataAsync(staticIdentifier);
            return Ok(result);
        }

        [HttpGet("section-data-ui/{staticIdentifier}")]
        public async Task<ActionResult> GetSectionDataForLanAsync(string staticIdentifier)
        {
         
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var response = await _cacheService.GetOrCreateAsync(
              $"section-data-{lang}-ui-{staticIdentifier}",
              async () =>
              {
                  // Fetch specialties from database or API
                  return await _sectionService.GetSectionDataForLanAsync(staticIdentifier);

              },
              TimeSpan.FromHours(1)// Cache expiration
          );
            return Ok(response);
        }

        [HttpPost("section-data/{staticIdentifier}")]
        public async Task<ActionResult<SectionDataDto>> CreateSectionData([FromBody] CreateSectionDTO createSectionDTO, string staticIdentifier)
        {
            await _sectionService.CreateSectionDataAsync(staticIdentifier, createSectionDTO);
            return Ok();
        }

        [HttpPost("section-data/{staticIdentifier}/LabelBarChart")]
        public async Task<ActionResult<SectionDataDto>> CreateSectionWithLabelBarChart([FromBody] CreateSectionWithLabelBarCharDTO createSectionDTO, string staticIdentifier)
        {
            await _sectionService.CreateSectionDataWitLabelChartDataAsync(staticIdentifier, createSectionDTO);
            return Ok();
        }
        [HttpPost("NumberSection/{staticIdentifier}")]
        public async Task<ActionResult<SectionDataDto>> CreateNumberSection([FromBody] NumberSectionDto numberSectionDto, string staticIdentifier)
        {
            await _sectionService.AddNumberSection(staticIdentifier, numberSectionDto);
            return Ok();
        }

        [HttpGet("GetNumberSection/{staticId}")]
        public async Task<ActionResult<SectionNumberResponseDto>> GetNumberSection(string staticId)
        {
            return  Ok(await _sectionService.GetNumberSection(staticId));
        }
        [HttpGet("GetNumberSectionUI/{staticId}")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<ActionResult<SectionNumberResponseDto>> GetNumberSectionUI(string staticId)
        {


            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var test = $"GetCachedNumberSection-{lang}-{staticId}";
            var response = await _cacheService.GetOrCreateAsync(
               $"GetCachedNumberSection-{lang}-{staticId}",
               async () =>
               {
                   // Fetch specialties from database or API
                   return await _sectionService.GetNumberSectionUI(staticId);
               },
               TimeSpan.FromHours(1)// Cache expiration
           );
            return Ok(response);
        }
        [HttpDelete("SectionNumber/{Id}")]
        public async Task<ActionResult> DeleteSectionNumber(int Id)
        {
            await _sectionService.DeleteSectionNumber(Id);
            return Ok();
        }
    }
}
