using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;


namespace MiningObservatory.DAL.Repositories
{
    public class StaticRepository : IStaticRepository
    {
        public StaticRepository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationContext _dbContext { get; }

        public async Task<PageHeader> GetPageHeaderByStaticIdAsync(string staticId)
        {
            return await _dbContext.PageHeader.FirstOrDefaultAsync(x => x.PageIdentifier == staticId);
        }

        public async Task<PageHeaderDTOUI> GetPageHeaderByStaticIdForLangAsync(string staticId, string lang)
        {
            return await _dbContext.PageHeader.Select(x => new PageHeaderDTOUI
            {
                PageIdentifier = x.PageIdentifier,
                Title = lang == "ar" ? x.Title : x.TitleEn,
                Content = lang == "ar" ? x.Content : x.ContentEn

            }).FirstOrDefaultAsync(x => x.PageIdentifier == staticId);
        }
        public async Task UpdatePageHeaderAsync(PageHeader pageHeader)
        {
            _dbContext.PageHeader.Update(pageHeader);
            await _dbContext.SaveChangesAsync();
        }


    }
}
