namespace MiningObservatory.Web.ViewModels.Public;

public class MaterialCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? MineralsImage { get; set; }
    public string ImageSrc { get; set; } = string.Empty;
}

public class MaterialsCarouselViewModel
{
    public string SectionTitle { get; set; } = string.Empty;
    public string ShowMoreLabel { get; set; } = string.Empty;
    public string? ShowMoreUrl { get; set; }
    public IReadOnlyList<MaterialCardViewModel> Items { get; set; } = Array.Empty<MaterialCardViewModel>();
    public bool HasItems => Items.Count > 0;
}
