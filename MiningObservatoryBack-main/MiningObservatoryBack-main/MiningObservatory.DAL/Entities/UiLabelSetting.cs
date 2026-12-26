using MiningObservatory.DAL.Common;

namespace MiningObservatory.DAL.Entities;

/// <summary>Configurable bilingual UI labels (e.g. replacement for ambiguous "Transactions").</summary>
public class UiLabelSetting : AuditableEntity
{
    public string Key { get; set; } = string.Empty;
    public string LabelAr { get; set; } = string.Empty;
    public string LabelEn { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public bool RequiresDepartmentApproval { get; set; }
    public bool IsActive { get; set; } = true;
}
