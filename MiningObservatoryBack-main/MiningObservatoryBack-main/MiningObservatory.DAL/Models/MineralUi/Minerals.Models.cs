

namespace MiningObservatory.DAL.Models.MineralUi
{
    public class MineralsUiDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string MineralsImage { get; set; }
        public string? GeologicalDescription { get; set; }
        public string? LocationDescription { get; set; }
        public string? MapReference { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; }
        public string? Status { get; set; }
        public int DisplayOrder { get; set; }

        public List<MineralsProprtyUiDto> Properties { get; set; }
        public List<MineralsIndustriesUiDto> Industries { get; set; }
        public List<MineralLocationUiDto> Locations { get; set; } = new();
        public List<MineralOreGradeUiDto> OreGrades { get; set; } = new();
    }
    public class MineralsIndustriesUiDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string industryImage { get; set; }
    }
    public class MineralsProprtyUiDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
    public class MineralLocationUiDto
    {
        public int Id { get; set; }
        public string? LocationDescription { get; set; }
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
    }

    public class MineralOreGradeUiDto
    {
        public int Id { get; set; }
        public string OreGrade { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string? Source { get; set; }
        public DateTime? VerifiedDate { get; set; }
    }
}
