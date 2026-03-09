

namespace ShopSphere.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? ParentCategoryId {  get; set; }
        public Category ParentCategory { get; set; }  //ye parentcategory ko represent karta hai
        
        public ICollection<Category> SubCategories { get; set; } //ye subcategories ko represent karta hai
		public ICollection<Product> Products { get; set; }

    }
}
