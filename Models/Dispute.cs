namespace ShopSphere.Models
{
    public class Dispute
    {
        public int DisputeId { get; set; }
        public int OrderId {  get; set; }
        public string RaisedBy { get; set;  }
        public string Issue {  get; set; }
        public string String {  get; set; }
        public Order Order { get; set; }
    }
}
