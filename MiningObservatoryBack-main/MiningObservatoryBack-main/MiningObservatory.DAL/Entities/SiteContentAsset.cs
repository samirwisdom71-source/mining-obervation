using MiningObservatory.DAL.Common;

namespace MiningObservatory.DAL.Entities;

/// <summary>CMS-managed bilingual media assets for public surfaces (e.g. About Observatory image).</summary>
public class SiteContentAsset : AuditableEntity
{
    public string Key { get; set; } = string.Empty;
    public string? ImageFileName { get; set; }
    public string AltTextAr { get; set; } = string.Empty;
    public string AltTextEn { get; set; } = string.Empty;
    public string? FallbackImageFileName { get; set; }
    public bool RequiresOfficialAsset { get; set; }
    public string? ContentNotes { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
