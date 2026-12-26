using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;

namespace MiningObservatory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }
        public INewsService _newsService { get; }

        [HttpPost]
        public async Task<IActionResult> Add(AddNewsDto addNewsDto)
        {
            return Ok(await _newsService.AddNewsAsync(addNewsDto));
        }
        [HttpPut]
        public async Task<IActionResult> update([FromForm]  UpdateNewsDto addNewsDto)
        {
            await _newsService.UpdateNewsAsync(addNewsDto);
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetPagedNews(int pageNumber = 1, int pageSize = 10)
        {
            var news = await _newsService.GetPagedNewsAsync(pageNumber, pageSize);
            return Ok(new { data = news.data , PageSize=news.PageSize, TotalPages = news.TotalPages, TotalRecords=news.TotalRecords, Page=news.Page });

        }
        
        [HttpGet("ApprovedNews")]
        public async Task<IActionResult> GetPagedApprovedNews(int pageNumber = 1, int pageSize = 10)
        {
            var news = await _newsService.GetPagedApprovedNewsAsync(pageNumber, pageSize);
            return Ok(new { data = news.data , PageSize=news.PageSize, TotalPages = news.TotalPages, TotalRecords=news.TotalRecords, Page=news.Page });

        }





        [HttpGet("{id}")]
        public async Task<ActionResult<NewResponseDto>> GetNewById(int id)
        {
            var news = await _newsService.GetById(id);
            return Ok(news);
        }



        [HttpGet("NewByIdUI/{id}")]
        public async Task<ActionResult<NewResponseDto>> GetNewByIdForLang(int id)
        {
            var news = await _newsService.GetByIdForLang(id);
            return Ok(news);
        }

        [HttpPut("ToggleNewsVisibility/{id}")]
        public async Task<IActionResult> ToggleNewsVisibility(int id, bool status)
        {
            await _newsService.ToggleNewsVisibilityAsync(id, status);
            return Ok();
        }
        [HttpGet("GetLatestNews")]
        public async Task<IActionResult> GetLatestNewsAsync()
        {
            var news = await _newsService.GetLatestNewsAsync();
            return Ok(news);
        }

        
        [HttpDelete("DeleteNews/{Id}")]
        public async Task<IActionResult> DeleteNews(int Id)
        {
            await _newsService.DeleteNewsAsync(Id);
            return Ok();
        }





    }
}
