namespace ShopSphere.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount {  get; set; }
        public string Status { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }  
        public PaymentReference PaymentReference { get; set; }
		public Shipment Shipment { get; set; }
		public ICollection<ReturnRequest> ReturnRequests {  get; set; }
        public ICollection<Dispute> Disputes { get; set; }

    }
}
