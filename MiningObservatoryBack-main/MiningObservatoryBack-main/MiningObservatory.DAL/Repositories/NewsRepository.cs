using Azure;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Repositories
{
    public class NewsRepository : BaseRepository<News>, INewsRepository
    {
        public NewsRepository(ApplicationContext context) : base(context)
        {
            _context = context;
        }

        public ApplicationContext _context { get; }

        public async Task<IEnumerable<News>> GetLatestNewsAsync()
        {
            // Project card fields only — Content/ContentEn are large and unused on Home.
            return await _context.News.AsNoTracking()
                .Where(x => x.IsApproved)
                .OrderByDescending(n => n.CreatedDate)
                .Take(6)
                .Select(n => new News
                {
                    Id = n.Id,
                    Title = n.Title,
                    TitleEn = n.TitleEn,
                    Summary = n.Summary,
                    SummaryEn = n.SummaryEn,
                    Author = n.Author,
                    PublishedDate = n.PublishedDate,
                    ImageUrl = n.ImageUrl,
                    CoverImagePath = n.CoverImagePath,
                    CreatedDate = n.CreatedDate,
                    IsApproved = n.IsApproved
                })
                .ToListAsync();
        }

        public async Task<PagedEntityResponseDto<News>> GetApprovedNewsAsync(int page,int  size)
        {
            var response = new PagedEntityResponseDto<News>();
            var paginator = PaginationService.GetPaginationMetadata(page, size, await _dbContext.News.Where(x=>x.IsApproved).CountAsync());
            response.PageSize = size;
            response.Page = page;
            response.NoRecords = paginator.NoRecords;
            response.TotalRecords = paginator.TotalRecords;
            response.TotalPages = paginator.TotalPages;
            response.data = await _dbContext.News.Where(x=>x.IsApproved).Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
            return response;
        }

        public async Task ToggleNewsVisibilityAsync(int id, bool status)
        {
            var newsToBeUpdated = await _context.News.FindAsync(id);
            if (newsToBeUpdated is  null)
            {
                throw new NotFoundException(nameof(newsToBeUpdated), id);
            }
            newsToBeUpdated.IsApproved = status;
            await _context.SaveChangesAsync();
        }
    }
}
