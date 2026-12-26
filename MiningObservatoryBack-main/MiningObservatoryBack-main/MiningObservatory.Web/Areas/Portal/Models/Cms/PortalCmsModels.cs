namespace MiningObservatory.Web.Areas.Portal.Models.Cms;

public sealed class PortalSectionEditModel
{
    public string StaticId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public List<PortalMetricCardModel> Cards { get; set; } = [];
    public string ChartType { get; set; } = "bar";
    public string ChartRawDataJson { get; set; } = "[]";
}

public sealed class PortalMetricCardModel
{
    public string MainTitle { get; set; } = string.Empty;
    public string MainTitleEn { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string SubtitleEn { get; set; } = string.Empty;
    public double Value { get; set; }
    public string? CategoryCode { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string PurposeEn { get; set; } = string.Empty;
    public int? ReportingYear { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class PortalNumberSectionEditModel
{
    public string StaticId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public List<PortalNumberCardModel> Cards { get; set; } = [];
}

public sealed class PortalNumberCardModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string StatisticsSummary { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public sealed class PortalPageHeaderEditModel
{
    public int Id { get; set; }
    public string PageIdentifier { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentEn { get; set; } = string.Empty;
}
