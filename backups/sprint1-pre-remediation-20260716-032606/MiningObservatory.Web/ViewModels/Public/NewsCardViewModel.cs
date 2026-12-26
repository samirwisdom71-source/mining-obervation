namespace MiningObservatory.Web.ViewModels.Public;

public class NewsCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public string? ImageUrl { get; set; }
    public string ImageSrc { get; set; } = string.Empty;
}

public class LatestNewsSectionViewModel
{
    public string SectionTitle { get; set; } = string.Empty;
    public string ShowMoreLabel { get; set; } = string.Empty;
    public IReadOnlyList<NewsCardViewModel> Items { get; set; } = Array.Empty<NewsCardViewModel>();
    public bool HasItems => Items.Count > 0;
}
