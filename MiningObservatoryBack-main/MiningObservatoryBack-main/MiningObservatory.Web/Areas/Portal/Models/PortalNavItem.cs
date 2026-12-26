namespace MiningObservatory.Web.Areas.Portal.Models;

public sealed class PortalNavItem
{
    public string Id { get; init; } = string.Empty;
    public string LabelAr { get; init; } = string.Empty;
    public string LabelEn { get; init; } = string.Empty;
    public string Href { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public string? Group { get; init; }
    public string[] Roles { get; init; } = [Infrastructure.AuthRoles.Admin, Infrastructure.AuthRoles.DataEntry];
    public bool IsEnabled { get; init; } = true;
    public bool IsDivider { get; init; }
    public IReadOnlyList<PortalNavItem> Children { get; init; } = Array.Empty<PortalNavItem>();

    public string Label(bool isRtl) => isRtl ? LabelAr : LabelEn;
}
