using MiningObservatory.DAL.Common;
namespace MiningObservatory.DAL.Entities
{
    public class InvestmentOpportunities:AuditableEntity
    {
        public string Title { get; set; }
        public string TitleEn { get; set; } 

        public string ExtraDetails { get; set; }
        public string ExtraDetailsEn { get; set; }

        public string? TotalImports { get; set; }
        public string? TotalExports { get; set; }
        public string body { get; set; }
        public string bodyEn { get; set; }
        public string Image { set; get; }
        public string ImageCoverPath { set; get; }
    }
}
