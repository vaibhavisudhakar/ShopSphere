
namespace ShopSphere.Models
{
    public class MarketplaceReport
    {
        public int MarketplaceReportId {  get; set; }
        public string Scope {  get; set; }
        public string Metrics {  get; set; }
        public DateTime GeneratedDate { get; set; }

    }
}