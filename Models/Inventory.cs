namespace ShopSphere.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public int? ProductId {  get; set; }
        public int SellerId { get; set; }
        public int AvailableQuantity { get; set; }
		public int ReorderThreshold { get; set; }
		public Product Product { get; set; }
        public Seller Seller { get; set; }
		
    }
}
