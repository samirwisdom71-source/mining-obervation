using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.MiningAreaMap;
using MiningObservatory.BLL.DTOs.MiningAreaMap.update;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MiningAreaMapsController : ControllerBase
    {
        private readonly IMiningAreaMapService _miningAreaMapService;

        public MiningAreaMapsController(IMiningAreaMapService miningAreaMapService)
        {
            _miningAreaMapService = miningAreaMapService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<MiningAreaMap>>> GetAll()
        {
            var result = await _miningAreaMapService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MiningAreaMap>> GetById(int id)
        {
            var result = await _miningAreaMapService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<MiningAreaMap>> Create([FromForm] CreateMiningAreaMapDto dto)
        {
            var createdEntity = await _miningAreaMapService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdEntity.Id }, createdEntity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateMiningAreaMapDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch.");

            await _miningAreaMapService.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _miningAreaMapService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            await _miningAreaMapService.DeleteAsync(entity);
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedEntityResponseDto<MiningAreaMapDto>>> GetPaged([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _miningAreaMapService.GetPagedResponseAsync(page, size);
            return Ok(result);
        }
    }
}
