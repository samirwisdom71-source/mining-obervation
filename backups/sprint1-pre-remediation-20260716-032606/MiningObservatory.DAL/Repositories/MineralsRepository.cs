using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models.MineralUi;
namespace MiningObservatory.DAL.Repositories
{
    public class MineralsRepository : BaseRepository<Mineral>, IMineralsRepository
    {
        public MineralsRepository(ApplicationContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationContext _dbContext { get; }

        public Task<Mineral> GetMineralTree(int id)
        {
            return _dbContext.Minerals.Include(x => x.Properties).Include(x => x.Industries).FirstOrDefaultAsync(x => x.Id == id);
        }
        public Task<MineralsUiDto> GetMineralTreeForLang(int id, string lang="ar")
        {
            return _dbContext.Minerals
                .Where(x => x.Id == id)
                .Select(x => new MineralsUiDto
                {
                    Id = x.Id,
                    Name = lang == "ar" ? x.Name : x.NameEn,
                    Description = lang =="ar"?x.Description:x.DescriptionEn,
                    MineralsImage = x.MineralsImage,
                    // Include specific properties for the 'Properties' entity
                    Properties = x.Properties.Select(p => new MineralsProprtyUiDto
                    {
                        Id = p.Id,  // Only select specific properties
                        Title = lang == "ar" ? p.Title : p.TitleEn,
                        Description = lang == "ar" ? p.Description : p.DescriptionEn
                    }).ToList(),
                    Industries = x.Industries.Select(i => new MineralsIndustriesUiDto
                    {
                        Id = i.Id,
                        Title = lang == "ar" ? i.Title : i.TitleEn,
                        industryImage = i.IndustryImage
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

    }
}
