using MiningObservatory.DAL.Common;

namespace MiningObservatory.DAL.Entities;

public class MineralImage : AuditableEntity
{
    public int MineralId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? AltTextAr { get; set; }
    public string? AltTextEn { get; set; }
    public bool IsMain { get; set; }
    public bool IsThumbnail { get; set; }
    public bool Visible { get; set; } = true;
    public int DisplayOrder { get; set; }
}
