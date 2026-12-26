using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models.Section;


namespace MiningObservatory.DAL.Repositories
{
    public class SectionRepository : BaseRepository<Section>, ISectionRepository
    {
        public SectionRepository(ApplicationContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public ApplicationContext _context { get; }

        public async Task<Section> GetNumberSection(string staticIdentifier)
        {
            return await _context.Sections.AsNoTracking()
                .Where(x => x.StaticIdentifier == staticIdentifier)
                .Include(x => x.SectionNumbers)
                .FirstOrDefaultAsync();
        }

        //public  async Task<Section> GetNumberSectionUIForLand(string staticIdentifier)
        //{
        //    return await _context.Sections.Where(x => x.StaticIdentifier == staticIdentifier).Include(x => x.SectionNumbers)
        //           .FirstOrDefaultAsync();
        //}
        public async Task<Section> GetSectionByIdAsync(string staticIdentifier)
        {
            return await _context.Sections.Where(x => x.StaticIdentifier == staticIdentifier)
                 .Include(x => x.MetricCards)
                 .Include(x => x.Graphs)
                     .ThenInclude(g => g.Rows)
                 .Include(x => x.SectionNumbers)
                       .FirstOrDefaultAsync();
        }

        public async Task<SectionDataDto> GetSectionDataAsync(string staticIdentifier)
            {
            var section = await _context.Sections
                .Include(s => s.Graphs)
                    .ThenInclude(g => g.Rows)  // Include data points for the graphs
                .Include(x => x.Graphs)
                    .ThenInclude(g => g.GraphSets)
                .Include(s => s.MetricCards)
                .FirstOrDefaultAsync(s => s.StaticIdentifier == staticIdentifier);

            if (section == null)
            {
                return null;  // Return null or handle as per your error handling strategy
            }



            var sectionData = new SectionDataDto
            {
                Title = section.Title,
                Description = section.Description,
                DescriptionEn = section.DescriptionEn,
                TitleEn=section.TitleEn,
                Graphs = section.Graphs.Select(g => new GraphDto
                {
                    Title = g.Title,
                    TitleEn = g.TitleEn,
                    ChartType = g.ChartType,
                    XCategory = g.XCategory,
                    GrapRawData=g.GrapRawData,
                    GrapTitleConfig=g.GrapTitleConfig,
                    LegendConfig=g.LegendConfig,
                    DataSetDtos = g.GraphSets.Select(x => new DataSetDto()
                    {
                        Name = x.Name,
                        NameEn = x.NameEn,
                        Data = x.Data,
                    }).ToList(),
                    Rows = g.Rows.Select(r => new DataPointDto
                    {
                        Name = r.Name,
                        NameEn=r.NameEn,
                        Value = r.Value
                    }).ToList()
                }).ToList(),
                Cards = section.MetricCards.Select(c => new CardDto
                {
                    MainTitle = c.MainTitle,
                    MainTitleEn=c.MainTitleEn,
                    Subtitle = c.Subtitle,
                    SubtitleEn=c.SubtitleEn,
                    Value = c.Value,
                    CategoryCode = c.CategoryCode,
                    Purpose = c.Purpose,
                    PurposeEn = c.PurposeEn,
                    ReportingYear = c.ReportingYear,
                    DisplayOrder = c.DisplayOrder,
                    IsActive = c.IsActive
                }).ToList()
            };
            return sectionData;
        }



        public async Task<CreateSectionDTOUI> GetSectionDataForLanAsync(string staticIdentifier, string lang)
        {
            // Public UI uses GrapRawData (and chart meta) — avoid Rows/GraphSets N+1 trees.
            var section = await _context.Sections
                .Include(s => s.Graphs)
                .Include(s => s.MetricCards)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StaticIdentifier == staticIdentifier);

            if (section == null)
            {
                return null;
            }

            return MapSectionForLan(section, lang, includeGraphs: true);
        }

        /// <summary>Cards-only projection for Home preview panels that never render charts.</summary>
        public async Task<CreateSectionDTOUI> GetSectionCardsForLanAsync(string staticIdentifier, string lang)
        {
            var section = await _context.Sections
                .Include(s => s.MetricCards)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StaticIdentifier == staticIdentifier);

            if (section == null)
                return null;

            return MapSectionForLan(section, lang, includeGraphs: false);
        }

        private static CreateSectionDTOUI MapSectionForLan(Section section, string lang, bool includeGraphs)
        {
            return new CreateSectionDTOUI
            {
                Title = lang == "ar" ? section.Title : section.TitleEn,
                Description = lang == "ar" ? section.Description : section.DescriptionEn,
                Graphs = includeGraphs
                    ? section.Graphs.Select(g => new GraphDtoUI
                    {
                        Title = lang == "ar" ? g.Title : g.TitleEn,
                        ChartType = g.ChartType,
                        XCategory = g.XCategory,
                        GrapRawData = g.GrapRawData,
                        GrapTitleConfig = g.GrapTitleConfig,
                        LegendConfig = g.LegendConfig,
                        DataSetDtos = new List<DataSetDtoUI>(),
                        Rows = new List<DataPointDtoUI>()
                    }).ToList()
                    : new List<GraphDtoUI>(),
                Cards = section.MetricCards
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.DisplayOrder)
                    .ThenBy(c => c.Id)
                    .Select(c => new CardDtoUI
                    {
                        MainTitle = LocalizedOrFallback(lang, c.MainTitle, c.MainTitleEn),
                        Subtitle = LocalizedOrFallback(lang, c.Subtitle, c.SubtitleEn),
                        Value = c.Value,
                        CategoryCode = c.CategoryCode,
                        Purpose = LocalizedOrFallback(lang, c.Purpose, c.PurposeEn),
                        ReportingYear = c.ReportingYear,
                        DisplayOrder = c.DisplayOrder
                    }).ToList()
            };
        }

        private static string LocalizedOrFallback(string lang, string? primary, string? secondary)
        {
            var preferAr = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
            var preferred = preferAr ? primary : secondary;
            var fallback = preferAr ? secondary : primary;
            if (!string.IsNullOrWhiteSpace(preferred))
                return preferred;
            return fallback ?? string.Empty;
        }
    }




  

}
