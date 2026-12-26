using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Graph: AuditableEntity
    {
        public string Title { get; set; } = " ";// Title of the graph
        public string? TitleEn { get; set; } = " ";
        public string ChartType { get; set; }  // Type of the chart (e.g., "bar", "pie", etc.)
        public ICollection<GraphDataPoint> Rows { get; set; }  // Data points for the graph
        public int SectionId { get; set; }  // Foreign key to the Section
        public List<string> XCategory { set; get; } = new List<string>() { "[]" };
        public List<GraphSet> GraphSets { set; get; }
        public string GrapRawData { set; get; } = " ";
        public string? GrapTitleConfig { set; get; } = "{}";
        public string? LegendConfig { set; get; } = "{}";
        public Section Section { get; set; }  // Navigation property to the Section
    }
}
