using MiningObservatory.DAL.Common;

namespace MiningObservatory.DAL.Entities;

public class MineralLocation : AuditableEntity
{
    public int MineralId { get; set; }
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
