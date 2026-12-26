namespace MiningObservatory.Web.ViewModels.Public;

public class HomeIndexViewModel
{
    public string ApiBaseUrl { get; set; } = string.Empty;
    public NumbersSectionViewModel? WorkforceNumbers { get; set; }
    public SectionMetricsViewModel? MiningFacilitiesPreview { get; set; }
    public SectionMetricsViewModel? LogisticsCompanies { get; set; }
    public LatestNewsSectionViewModel LatestNews { get; set; } = new();
    public MiningMapsSectionViewModel? MiningMaps { get; set; }
    public SearchScaffoldViewModel Search { get; set; } = new();
    public bool IsRtl { get; set; } = true;
}
