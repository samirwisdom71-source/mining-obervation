namespace MiningObservatory.Web.ViewModels.Public;

public class NumberCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string StatisticsSummary { get; set; } = string.Empty;
    public string? Icon { get; set; }
}

public class NumbersSectionViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<NumberCardViewModel> Cards { get; set; } = Array.Empty<NumberCardViewModel>();
    public bool HasCards => Cards.Count > 0;

    public bool HasContent =>
        !string.IsNullOrWhiteSpace(Title)
        || !string.IsNullOrWhiteSpace(Description)
        || HasCards;
}
