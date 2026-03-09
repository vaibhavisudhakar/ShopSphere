
using System.ComponentModel;

namespace ShopSphere.Models;

public class Product
{
    public int ProductId {  get; set; }
    public int? SellerId { get; set; }
    public string ProductName { get; set; } 
    public int? CategoryId { get; set; }
    //public CategoryDTO Category { get; set; }
    public string SKU { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = null!;
	public Seller Seller { get; set; }

    public Category? Category { get; set; }

	public ICollection<ProductAttribute>? ProductAttributes { get; set; }
	
    public Inventory Inventory { get; set; }

	//public ICollection<OrderItem>OrderItems { get; set; }

}
