using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models.Section
{
    public class SectionDataDto
    {
        public string Title { get; set; }  // Section title
        public string? TitleEn { get; set; }  // Section title
        public string Description { get; set; }  // Section description
        public string? DescriptionEn { get; set; }  // Section description
        public List<GraphDto> Graphs { get; set; }  // List of graphs
        public List<GraphLabelBarChartDto> LabelBarChartDtos { get; set; }  // List of graphs
        public List<CardDto> Cards { get; set; }  // List of cards
    }

    public class GraphDto
    {
        public string? Title { get; set; }  // Title of the graph
        public string? TitleEn { get; set; }  // Title of the graph
        public string ChartType { get; set; }  // Type of the chart (e.g., "bar", "pie", etc.)
        public List<string>? XCategory { get; set; }
        public List<DataSetDto>? DataSetDtos { get; set; }
        public string GrapRawData { get; set; }
        public string? GrapTitleConfig { get; set; }
        public string? LegendConfig { get; set; }
        public List<DataPointDto>? Rows { get; set; }  // Data points for the graph
    }
     public class GraphLabelBarChartDto
    {
        public string? Title { get; set; }  // Title of the graph
        public string? TitleEn { get; set; }  // Title of the graph
        public string ChartType { get; set; }  // Type of the chart (e.g., "bar", "pie", etc.)
        public string GrapRawData { get; set; }
        public string? GrapTitleConfig { get; set; }
        public string? LegendConfig { get; set; }

        public List<DataSetDto> Rows { get; set; }  // Data points for the graph// Data points for the graph
    }

    public class DataPointDto
    {
        public string Name { get; set; }  
        public string? NameEn { get; set; }  
        public string Value { get; set; }  
    }
     public class DataSetDto
    {
        public string Name { get; set; }  // Data point label
        public string? NameEn { get; set; }  // Data point label
        public List<string> Data { get; set; }  // Data point value
    }

    public class CardDto
    {

        public string MainTitle { get; set; }   // e.g., "إجمالي عدد المواد"
        public string? MainTitleEn { get; set; }   // e.g., "إجمالي عدد المواد"
        public double Value { get; set; }       // e.g., 40.06
        public string Subtitle { get; set; }    // e.g., "مادة تعدينية"
        public string? SubtitleEn { get; set; }    // e.g., "مادة تعدينية"
        public string? CategoryCode { get; set; }
        public string? Purpose { get; set; }
        public string? PurposeEn { get; set; }
        public int? ReportingYear { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

}
