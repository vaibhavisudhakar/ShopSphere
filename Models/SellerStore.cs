namespace ShopSphere.Models
{
    public class SellerStore
    {
        public int SellerStoreId { get; set; }
        public int? SellerId {  get; set; }
        public string CategoryFocus {  get; set; }
        public decimal Rating {  get; set; }
        public string Status { get; set; }

        public Seller Seller { get; set; }

    }
}
