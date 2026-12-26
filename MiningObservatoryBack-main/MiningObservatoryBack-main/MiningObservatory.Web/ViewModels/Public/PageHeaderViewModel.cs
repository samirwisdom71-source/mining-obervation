namespace MiningObservatory.Web.ViewModels.Public;

public class PageHeaderViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PageIdentifier { get; set; }
    public bool HasContent => !string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Content);
}
