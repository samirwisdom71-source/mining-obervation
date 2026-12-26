using MiningObservatory.DAL.Common;

namespace MiningObservatory.DAL.Entities;

public class MineralOreGrade : AuditableEntity
{
    public int MineralId { get; set; }
    public string OreGrade { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string? Source { get; set; }
    public DateTime? VerifiedDate { get; set; }
    public bool Approved { get; set; }
    public bool Visible { get; set; } = true;
    public int DisplayOrder { get; set; }
}
