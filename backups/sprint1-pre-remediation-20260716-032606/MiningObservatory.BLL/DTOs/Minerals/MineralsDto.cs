using Microsoft.AspNetCore.Http;
namespace MiningObservatory.BLL.DTOs.Minerals
{
    public class MineralsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public IFormFile MineralsImage { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesDto> Industries { get; set; }
    }
    public class MineralsUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public string? MineralsImagePath { get; set; }
        public IFormFile? MineralsImage { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesDto> Industries { get; set; }
    }
    public class MineralsResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public string MineralsImage { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesResponseDto> Industries { get; set; }
    }
    public class MineralsProprtyDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? TitleEn { get; set; }
        public string Description { get; set; }
        public string? DescriptionEn { get; set; }
    }
    public class MineralsIndustriesDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? TitleEn { get; set; }
        public IFormFile? IndustryImage { get; set; }
        public string? IndustryImagePath { get; set; }
    }
    public class MineralsIndustriesResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string IndustryImage { get; set; }

    }
}
