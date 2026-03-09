using ShopSphere.DTO;
using ShopSphere.Models;

namespace ShopSphere.Services.Interfaces
{
	public interface ISellerService
	{
		Task<Seller> CreateSellerProfile(SellerDTO dto);

		Task<Seller> GetSellerProfile(int id);

		Task<List<Seller>> GetAllSellers();
	}
}
