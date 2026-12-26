using AutoMapper;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.DTOs.MiningAreaMap.update;
using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.DTOs.Recommendation;
using MiningObservatory.BLL.DTOs.Section;
using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Migrations;
using MiningObservatory.DAL.Models.Section;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MiningObservatory.BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<News, AddNewsDto>().ReverseMap();
            CreateMap<News, NewResponseDto>().ReverseMap();
            CreateMap<CardDto, MetricCard>().ReverseMap();
            CreateMap<GraphDto, Graph>().ReverseMap();
            CreateMap<Section, SectionDataDto>().ReverseMap();
            CreateMap<GraphDataPoint, DataPointDto>().ReverseMap();
            CreateMap<GraphSets, DataSetDto>().ReverseMap();
            CreateMap<MineralsDto, Mineral>().ReverseMap();
            CreateMap<MineralsProprtyDto, MineralsProprty>().ReverseMap();
            CreateMap<MineralsIndustries, MineralsIndustriesDto>().ReverseMap();
            CreateMap<MineralsIndustries, MineralsIndustriesResponseDto>().ReverseMap();
            CreateMap<StudyCategoryDto, StudyCategory>().ReverseMap();
            CreateMap<Study, StudyDto>().ReverseMap();
            CreateMap<Mineral, MineralsResponseDto>().ReverseMap();
            CreateMap<StudyCategoryListDto, StudyCategory>().ReverseMap();
            CreateMap<StudyResponseDTO, Study>().ReverseMap();
            CreateMap<PageHeaderDto, PageHeader>().ReverseMap();
            CreateMap<CompanyProfileDto,CompanyProfile>().ReverseMap();
            CreateMap<CompanyProductDTO, CompanyProduct>().ReverseMap();
            CreateMap<NumberSectionCardDTO, SectionNumber>().ReverseMap();
            CreateMap<RecommendationDto, Recommendation>().ReverseMap();
            CreateMap<MiningAreaMap, UpdateMiningAreaMapDto>().ReverseMap();
            CreateMap<StudyAttachmentUIDto, StudyAttachment>().ReverseMap();
        }
    }
}
