namespace ShopSphere.Models;

public class Seller
{
    public int SellerId {  get; set; }
    public int? UserId { get; set; }
    public string StoreName { get; set; } = null!;
    public string ComplianceStatus {  get; set; } = null!;
	public User? User { get; set; }
	public ICollection<Product> Products { get; set; }
    public ICollection<SellerStore> SellerStores { get; set; }

   
    //public ICollection<Inventory>Inventories { get; set; }

}
