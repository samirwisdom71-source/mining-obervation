namespace MiningObservatory.Web.ViewModels.Public;

public class MineralsIndexViewModel
{
    public PageHeaderViewModel PageHeader { get; set; } = new();
    public SectionMetricsViewModel? RawMaterials { get; set; }
    public SectionMetricsViewModel? MineralsSectionTwo { get; set; }
    public MaterialsCarouselViewModel MineralsCarousel { get; set; } = new();
    public MiningMapsSectionViewModel MiningMaps { get; set; } = new();
    public bool IsRtl { get; set; } = true;
}
