using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Services;

namespace MiningObservatory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MineralsController : ControllerBase
    {
        public MineralsController(IMineralsService mineralsService)
        {
            _mineralsService = mineralsService;
        }

        public IMineralsService _mineralsService { get; }

        [HttpPost]
        public async Task<IActionResult> Mineral([FromForm]  MineralsDto mineralsDto)
        {
            var result = await _mineralsService.AddMineralsAsync(mineralsDto);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetPagedMinerals(int pageNumber = 1, int pageSize = 10)
        {
            var minerals = await _mineralsService.GetPagedMineralsAsync(pageNumber, pageSize);
            return Ok(new { data = minerals.data, PageSize = minerals.PageSize, TotalPages = minerals.TotalPages, TotalRecords = minerals.TotalRecords, Page = minerals.Page });
        }     
        [HttpGet("PagedMineralsUI")]
        public async Task<IActionResult> GetPagedMineralsUI(int pageNumber = 1, int pageSize = 10)
        {
            var minerals = await _mineralsService.GetPagedMineralsForLangAsync(pageNumber, pageSize);
            return Ok(new { data = minerals.data, PageSize = minerals.PageSize, TotalPages = minerals.TotalPages, TotalRecords = minerals.TotalRecords, Page = minerals.Page });
        }
        [HttpGet("{id}")]
        public async  Task<IActionResult> Mineral(int id)
        {
          return Ok(await _mineralsService.GetMineralTree(id));
        }
        
        [HttpGet("LocalMineral/{id}")]
        public async  Task<IActionResult> getMineralForLang(int id)
        {
          return Ok(await _mineralsService.GetMineralTreeForLang(id));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMineral(MineralsUpdateDto mineralsDto) 
        {
            await _mineralsService.UpdateMineralsAsync(mineralsDto);
            return Ok();
        }
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteMineral(int Id)
        {
            await _mineralsService.DeleteMineralsAsync(Id);
            return Ok();
        }

    }
}
