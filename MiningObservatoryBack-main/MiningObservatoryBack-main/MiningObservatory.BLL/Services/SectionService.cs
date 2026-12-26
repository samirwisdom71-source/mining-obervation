using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL.DTOs.Section;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models.Section;


namespace MiningObservatory.BLL.Services
{
    public class SectionService : ISectionService
    {
        public SectionService(ISectionRepository sectionRepository, ICacheService cacheService, IHttpContextAccessor httpContextAccessor, IMapper mapper, ISectionNumberRepository sectionNumberRepository)
        {
            _sectionRepository = sectionRepository;
            _cacheService = cacheService;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _sectionNumberRepository = sectionNumberRepository;
        }

        public ISectionRepository _sectionRepository { get; }
        public ICacheService _cacheService { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }
        public IMapper _mapper { get; }
        public ISectionNumberRepository _sectionNumberRepository { get; }

        public async Task<SectionNumberResponseDto> GetNumberSection(string staticIdentifier)
        {
            var rslt = await _sectionRepository.GetNumberSection(staticIdentifier);
            if (rslt is null)
            {
                throw new NotFoundException(nameof(rslt), staticIdentifier);
            }
            var response = new SectionNumberResponseDto();
            response.Id = rslt.Id;
            response.Title = rslt.Title;
            response.TitleEn = rslt.TitleEn;
            response.Description = rslt.Description;
            response.DescriptionEn = rslt.DescriptionEn;
            response.SectionNumbers = rslt.SectionNumbers.Select(x => new NumberSectionCardDTO()
            {
                Id = x.Id,
                Title = x.Title,
                TitleEn = x.TitleEn,
                Number = x.Number,
                StatisticsSummary= x.StatisticsSummary,
                Icon = x.Icon,
            }).ToList();
            return response;
        }

        public async Task AddNumberSection(string StaticSectionId, NumberSectionDto numberSectionDto)
        {
            var sectionNumber = numberSectionDto.SectionNumbers.Select(x => new SectionNumber()
            {
                Title = x.Title,
                TitleEn = x.TitleEn,
                Icon = x.Icon,
                Number = 0,
                StatisticsSummary=x.StatisticsSummary

            }).ToList();

            var entityTobUbdated = await _sectionRepository.GetSectionByIdAsync(StaticSectionId);
            if (entityTobUbdated is not null)
            {
                
                entityTobUbdated.Title = numberSectionDto.Title;
                entityTobUbdated.TitleEn = numberSectionDto.TitleEn;
                entityTobUbdated.Description = numberSectionDto.Description;
                entityTobUbdated.DescriptionEn = numberSectionDto.DescriptionEn;
                entityTobUbdated.SectionNumbers = sectionNumber;
                await _sectionRepository.UpdateAsync(entityTobUbdated);
                _cacheService.Remove($"GetCachedNumberSection-ar-{StaticSectionId}");
                _cacheService.Remove($"GetCachedNumberSection-en-us-{StaticSectionId}");
            }
            else
            {
                var section = new Section();
                section.Title = numberSectionDto.Title;
                section.TitleEn = numberSectionDto.TitleEn;
                section.StaticIdentifier = StaticSectionId;
                section.Description = numberSectionDto.Description;
                section.DescriptionEn = numberSectionDto.DescriptionEn;
                section.SectionNumbers = sectionNumber;
                await _sectionRepository.AddAsync(section);
            }



        }

        public async Task CreateSectionDataAsync(string StaticSectionId, CreateSectionDTO createSectionDTO)
        {
            var cards = _mapper.Map<List<MetricCard>>(createSectionDTO.Cards);
            var graphs = _mapper.Map<List<Graph>>(createSectionDTO.Graph);
            if (graphs[0].Title is null)
            {
                graphs[0].Title = " ";
            }


            var entityTobUbdated = await _sectionRepository.GetSectionByIdAsync(StaticSectionId);
            entityTobUbdated.Graphs.Clear(); // Clear existing graphs
            entityTobUbdated.Graphs = graphs.Take(1).ToList(); //
            if (entityTobUbdated is not null)
            {

                entityTobUbdated.MetricCards = cards;
                entityTobUbdated.Graphs = graphs;
                entityTobUbdated.StaticIdentifier = StaticSectionId;
                entityTobUbdated.Title = createSectionDTO.Title;
                entityTobUbdated.TitleEn = createSectionDTO.TitleEn;
                entityTobUbdated.Description = createSectionDTO.Description;
                entityTobUbdated.DescriptionEn = createSectionDTO.DescriptionEn;
                await _sectionRepository.UpdateAsync(entityTobUbdated);
                _cacheService.Remove($"section-data-ar-ui-{StaticSectionId}");
                _cacheService.Remove($"section-data-en-us-ui-{StaticSectionId}");

            }
            else
            {
                var sectionToBeAddedOrUpdated = new Section();
                sectionToBeAddedOrUpdated.MetricCards = cards;
                sectionToBeAddedOrUpdated.Graphs = graphs.Take(1).ToList();
                sectionToBeAddedOrUpdated.StaticIdentifier = StaticSectionId;
                sectionToBeAddedOrUpdated.Title = createSectionDTO.Title;
                sectionToBeAddedOrUpdated.Description = createSectionDTO.Description;
                await _sectionRepository.AddAsync(sectionToBeAddedOrUpdated);
            }
        }

        public async Task CreateSectionDataWitLabelChartDataAsync(string StaticSectionId, CreateSectionWithLabelBarCharDTO createSectionDTO)
        {

            //===============populate Dto===========
            var cards = _mapper.Map<List<MetricCard>>(createSectionDTO.Cards);
            var entity = new Section();
            entity.Title = createSectionDTO.Title;
            entity.TitleEn = createSectionDTO.Title;
            entity.StaticIdentifier = StaticSectionId;
            entity.Description = createSectionDTO.Description;
            entity.DescriptionEn = createSectionDTO.Description;
            entity.MetricCards = _mapper.Map<List<MetricCard>>(cards);
            var graphsFromDTo = createSectionDTO.Graph.Select(g => new Graph
            {
                Title = g.Title,
                TitleEn = g.TitleEn,
                ChartType = g.ChartType,
                GrapTitleConfig = g.GrapTitleConfig,
                LegendConfig = g.LegendConfig,
                GrapRawData = g.GrapRawData,
                XCategory = g.Rows != null && g.Rows.Any()

             ? g.Rows.First().Data
             : null, // Handle cases where Rows is null or empty
                GraphSets = g.Rows?
             .Skip(1) // Skip the first item
             .Select(row => new GraphSet
             {
                 Data = row.Data,
                 Name = row.Name,
                 NameEn = row.NameEn
             }).ToList() ?? new List<GraphSet>()
            }).ToList();
            entity.Graphs = graphsFromDTo;
            //===============populate Dto===========
            var entityTobUbdated = await _sectionRepository.GetSectionByIdAsync(StaticSectionId);
            if (entityTobUbdated is not null)
            {
                entityTobUbdated.MetricCards = cards;
                entityTobUbdated.Graphs = graphsFromDTo;
                entityTobUbdated.StaticIdentifier = StaticSectionId;
                entityTobUbdated.Title = createSectionDTO.Title;
                entityTobUbdated.TitleEn = createSectionDTO.TitleEn;
                entityTobUbdated.Description = createSectionDTO.Description;
                entityTobUbdated.DescriptionEn = createSectionDTO.DescriptionEn;
                await _sectionRepository.UpdateAsync(entityTobUbdated);
                _cacheService.Remove($"section-data-ar-ui-{StaticSectionId}");
                _cacheService.Remove($"section-data-en-us-ui-{StaticSectionId}");
            }
            else
            {
                await _sectionRepository.AddAsync(entity);
            }



        }

        public async Task<SectionDataDto> GetSectionDataAsync(string staticIdentifier)
        {
            return await _sectionRepository.GetSectionDataAsync(staticIdentifier);
        }


        public async Task<CreateSectionDTOUI> GetSectionDataForLanAsync(string staticIdentifier)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            return await _sectionRepository.GetSectionDataForLanAsync(staticIdentifier, lang);
        }

        public async Task<CreateSectionDTOUI> GetSectionCardsForLanAsync(string staticIdentifier)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            return await _sectionRepository.GetSectionCardsForLanAsync(staticIdentifier, lang);
        }

        public async Task DeleteSectionNumber(int id)
        {

            var entityTobeDeleted = await _sectionNumberRepository.GetByIdAsync(id);
            if (entityTobeDeleted is null)
            {
                throw new NotFoundException(nameof(entityTobeDeleted), id);
            }
            await _sectionNumberRepository.DeleteAsync(entityTobeDeleted);
        }

        public async Task<SectionNumberResponseUI> GetNumberSectionUI(string staticIdentifier)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var rslt = await _sectionRepository.GetNumberSection(staticIdentifier);
            if (rslt is null)
            {
                throw new NotFoundException(nameof(rslt), staticIdentifier);
            }
            var response = new SectionNumberResponseUI();
            response.Id = rslt.Id;
            response.Title = lang == "ar" ? rslt.Title : rslt.TitleEn;
            response.Description = lang == "ar" ? rslt.Description : rslt.DescriptionEn;
            response.SectionNumbers = rslt.SectionNumbers.Select(x => new NumberSectionCardDTOUI()
            {
                Id = x.Id,
                Title = lang == "ar" ? x.Title : x.TitleEn,
                StatisticsSummary = x.StatisticsSummary,
                Icon = x.Icon,
            }).ToList();
            return response;
        }
    }
}
