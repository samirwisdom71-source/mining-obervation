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
            return _dbContext.Minerals
                .Include(x => x.Properties)
                .Include(x => x.Industries)
                .Include(x => x.Images)
                .Include(x => x.Locations)
                .Include(x => x.OreGrades)
                .FirstOrDefaultAsync(x => x.Id == id);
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
                    GeologicalDescription = lang == "ar" ? x.GeologicalDescriptionAr : x.GeologicalDescriptionEn,
                    LocationDescription = lang == "ar" ? x.LocationDescriptionAr : x.LocationDescriptionEn,
                    MapReference = x.MapReference,
                    ReferenceSource = x.ReferenceSource,
                    VerifiedBy = x.VerifiedBy,
                    LastReviewed = x.LastReviewed,
                    Approved = x.Approved,
                    Visible = x.Visible,
                    Status = x.Status,
                    DisplayOrder = x.DisplayOrder,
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
                    }).ToList(),
                    Locations = x.Locations
                        .Where(l => l.Approved && l.Visible)
                        .OrderBy(l => l.DisplayOrder)
                        .Select(l => new MineralLocationUiDto
                        {
                            Id = l.Id,
                            LocationDescription = lang == "ar" ? l.LocationDescriptionAr : l.LocationDescriptionEn,
                            GisReference = l.GisReference,
                            MapLayer = l.MapLayer,
                            Governorate = l.Governorate,
                            Region = l.Region,
                            Latitude = l.Latitude,
                            Longitude = l.Longitude,
                            GeoJson = l.GeoJson,
                            ReferenceSource = l.ReferenceSource,
                            VerifiedBy = l.VerifiedBy,
                            LastReviewed = l.LastReviewed
                        }).ToList(),
                    OreGrades = x.OreGrades
                        .Where(g => g.Approved && g.Visible)
                        .OrderBy(g => g.DisplayOrder)
                        .Select(g => new MineralOreGradeUiDto
                        {
                            Id = g.Id,
                            OreGrade = g.OreGrade,
                            Unit = g.Unit,
                            Source = g.Source,
                            VerifiedDate = g.VerifiedDate
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

    }
}
