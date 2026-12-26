using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models.Section
{
  
    public class CreateSectionDTOUI
    {

        public string Title { get; set; }
        public string Description { get; set; }
        public List<CardDtoUI> Cards { get; set; }
        public List<GraphDtoUI> Graphs { get; set; }
    }

    public class CardDtoUI
    {

        public string MainTitle { get; set; }   
        public double Value { get; set; }      
        public string Subtitle { get; set; }
        public string? CategoryCode { get; set; }
        public string? Purpose { get; set; }
        public int? ReportingYear { get; set; }
        public int DisplayOrder { get; set; }
    }


    public class GraphDtoUI
    {
        public string? Title { get; set; } 
        public string ChartType { get; set; }  
        public List<string>? XCategory { get; set; }
        public List<DataSetDtoUI>? DataSetDtos { get; set; }
        public string GrapRawData { get; set; }
        public string? GrapTitleConfig { get; set; }
        public string? LegendConfig { get; set; }

        public List<DataPointDtoUI>? Rows { get; set; }  


    }

    public class DataPointDtoUI
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
    public class DataSetDtoUI
    {
        public string Name { get; set; }  // Data point label
        public List<string> Data { get; set; }  // Data point value
    }

}
