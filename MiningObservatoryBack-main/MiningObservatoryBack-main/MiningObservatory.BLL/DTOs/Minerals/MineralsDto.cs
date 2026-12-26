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
        public string? GeologicalDescriptionAr { get; set; }
        public string? GeologicalDescriptionEn { get; set; }
        public string? LocationDescriptionAr { get; set; }
        public string? LocationDescriptionEn { get; set; }
        public string? MapReference { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public string? Status { get; set; }
        public int DisplayOrder { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesDto> Industries { get; set; }
        public List<MineralLocationDto> Locations { get; set; } = new();
        public List<MineralOreGradeDto> OreGrades { get; set; } = new();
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
        public string? GeologicalDescriptionAr { get; set; }
        public string? GeologicalDescriptionEn { get; set; }
        public string? LocationDescriptionAr { get; set; }
        public string? LocationDescriptionEn { get; set; }
        public string? MapReference { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public string? Status { get; set; }
        public int DisplayOrder { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesDto> Industries { get; set; }
        public List<MineralLocationDto> Locations { get; set; } = new();
        public List<MineralOreGradeDto> OreGrades { get; set; } = new();
    }
    public class MineralsResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public string MineralsImage { get; set; }
        public string? GeologicalDescriptionAr { get; set; }
        public string? GeologicalDescriptionEn { get; set; }
        public string? LocationDescriptionAr { get; set; }
        public string? LocationDescriptionEn { get; set; }
        public string? MapReference { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public string? Status { get; set; }
        public int DisplayOrder { get; set; }

        public List<MineralsProprtyDto> Properties { get; set; }
        public List<MineralsIndustriesResponseDto> Industries { get; set; }
        public List<MineralLocationDto> Locations { get; set; } = new();
        public List<MineralOreGradeDto> OreGrades { get; set; } = new();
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
    public class MineralLocationDto
    {
        public int Id { get; set; }
        public string? LocationDescriptionAr { get; set; }
        public string? LocationDescriptionEn { get; set; }
        public string? GisReference { get; set; }
        public string? MapLayer { get; set; }
        public string? Governorate { get; set; }
        public string? Region { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? GeoJson { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    public class MineralOreGradeDto
    {
        public int Id { get; set; }
        public string OreGrade { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string? Source { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}
