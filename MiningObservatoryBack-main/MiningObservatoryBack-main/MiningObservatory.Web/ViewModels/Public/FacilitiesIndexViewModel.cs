namespace MiningObservatory.Web.ViewModels.Public;

public class FacilitiesIndexViewModel
{
    public PageHeaderViewModel PageHeader { get; set; } = new();
    public SectionMetricsViewModel? MiningFacilityData { get; set; }
    public SectionMetricsViewModel? MiningfacilitiesByActivity { get; set; }
    public NumbersSectionViewModel? WorkforceNumbers { get; set; }
    public IReadOnlyList<FacilityMapMarkerViewModel> MapMarkers { get; set; } = Array.Empty<FacilityMapMarkerViewModel>();
    public string ApiBaseUrl { get; set; } = string.Empty;
    public bool IsRtl { get; set; } = true;
}
