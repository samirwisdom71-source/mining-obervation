namespace MiningObservatory.Web.ViewModels.Public;

public class MetricCardViewModel
{
    public string MainTitle { get; set; } = string.Empty;
    public double Value { get; set; }
    public string Subtitle { get; set; } = string.Empty;
    public string? CategoryCode { get; set; }
    public string? Purpose { get; set; }
    public int? ReportingYear { get; set; }
    public int DisplayOrder { get; set; }
}

public class SectionMetricsViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<MetricCardViewModel> Cards { get; set; } = Array.Empty<MetricCardViewModel>();
    public bool HasCards => Cards.Count > 0;
    public bool ShowChartPanel { get; set; }
    /// <summary>ECharts option JSON from CMS (first graph).</summary>
    public string? ChartOptionsJson { get; set; }
    public string? ChartType { get; set; }
    public string? ChartTitleConfigJson { get; set; }
    public string? ChartLegendConfigJson { get; set; }
    public string ChartElementId { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>Optional aggregate total when categories are shown separately.</summary>
    public double? AggregateTotal { get; set; }
    public int? ReportingYear { get; set; }
    public string? TransactionsLabel { get; set; }

    public bool HasContent =>
        !string.IsNullOrWhiteSpace(Title)
        || !string.IsNullOrWhiteSpace(Description)
        || HasCards
        || ShowChartPanel;
}
