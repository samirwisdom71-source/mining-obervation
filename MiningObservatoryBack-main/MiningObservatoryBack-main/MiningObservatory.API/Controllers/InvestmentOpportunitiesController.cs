using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;

namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestmentOpportunitiesController : ControllerBase
    {
        public InvestmentOpportunitiesController(IInvestmentOpportunitiesService investmentOpportunitiesService, IHttpContextAccessor httpContextAccessor)
        {
            _InvestmentOpportunitiesService = investmentOpportunitiesService;
            _httpContextAccessor = httpContextAccessor;
        }

        public IInvestmentOpportunitiesService _InvestmentOpportunitiesService { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }

        [HttpPost]
        public async Task<IActionResult> InvestmentOpportunities([FromForm] InvestmentOpportunitiesDto investmentOpportunitiesDto)
        {
            var result = await _InvestmentOpportunitiesService.AddInvestmentOpportunitiesAsync(investmentOpportunitiesDto);
            return Ok(result);
        }
        [HttpPut("{Id}")]
        public async Task<IActionResult> InvestmentOpportunities([FromForm] InvestmentOpportunitiesDto investmentOpportunitiesDto, int Id)
        {
            await _InvestmentOpportunitiesService.UpdateInvestmentOpportunitiesAsync(investmentOpportunitiesDto, Id);
            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> GetPagedInvestmentOpportunities(int pageNumber = 1, int pageSize = 10)
        {
            var result = await _InvestmentOpportunitiesService.GetPagedInvestmentOpportunitiesAsync(pageNumber, pageSize);
            return Ok(new
            {
                data = result.data.Select(x => new InvestmentOpportunitiesResponseDto()
                {
                    Id = x.Id,
                    Image = x.Image,
                    Title = x.Title,
                    IsApproved = x.IsApproved,
                    ExtraDetails=x.ExtraDetails,
                    ExtraDetailsEn=x.ExtraDetailsEn
                }),
                PageSize = result.PageSize,
                TotalPages = result.TotalPages,
                TotalRecords = result.TotalRecords,
                Page = result.Page
            });
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteInvestmentOpportunity(int Id)
        {
            await _InvestmentOpportunitiesService.DeleteInvestmentOpportunitiesAsync(Id);
            return Ok();

        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            return Ok(await _InvestmentOpportunitiesService.GetById(Id));

        }


        [HttpGet("InvestmentOpportunitiesUI/{Id}")]
        public async Task<IActionResult> GetByIdForUI(int Id)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();

            var entity = await _InvestmentOpportunitiesService.GetById(Id);
            var tobeReturned=new InvestmentOpportunitiesDTOU()
            {
                body= lang=="ar"?entity.body:entity.bodyEn,
                Title=lang=="ar"?entity.Title:entity.TitleEn,
                ImageCoverPath=entity.ImageCoverPath,
                TotalImports=entity.TotalImports,
                TotalExports=entity.TotalExports,
            };
            return Ok(tobeReturned);

        }
        [HttpGet("ApprovedInvestmentOpportunities")]
        public async Task<IActionResult> GetApprovedInvestmentOpportunities(int pageNumber = 1, int pageSize = 10)
        {

            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var result = await _InvestmentOpportunitiesService.GetApprovedInvestmentOpportunities(pageNumber, pageSize);
            return Ok(new
            {
                data = result.data.Select(x => new InvestmentOpportunitiesResponseDto()
                {
                    Id = x.Id,
                    Image = x.Image,
                    Title = lang=="ar"? x.Title:x.TitleEn,
                    ExtraDetails = x.ExtraDetails,
                    ExtraDetailsEn=x.ExtraDetailsEn
                }),
                PageSize = result.PageSize,
                TotalPages = result.TotalPages,
                TotalRecords = result.TotalRecords,
                Page = result.Page
            });
        }

        [HttpPut("ToggleInvestmentOpportunitiesVisibility/{id}")]
        public async Task<IActionResult> ToggleInvestmentOpportunitiesVisibilityAsync(int id, bool status)
        {
            await _InvestmentOpportunitiesService.ToggleInvestmentOpportunitiesVisibilityAsync(id, status);
            return Ok();
        }
    }
}
