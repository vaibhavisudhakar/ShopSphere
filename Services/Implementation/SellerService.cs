using Microsoft.EntityFrameworkCore;
using ShopSphere.DTO;
using ShopSphere.Models;
using ShopSphere.Services.Interfaces;
using System.ComponentModel.Design;

namespace ShopSphere.Services.Implementation
{
	public class SellerService : ISellerService
	{
		private readonly ShopShpereDbContext _context;

		public SellerService(ShopShpereDbContext context)
		{
			_context = context;
		}

		public async Task<Seller> CreateSellerProfile(SellerDTO dto)
		{
			var seller = new Seller
			{
				UserId = dto.UserId,
				StoreName = dto.StoreName,
				ComplianceStatus = dto.ComplianceStatus
			};

			_context.Sellers.Add(seller);
			await _context.SaveChangesAsync();

			return seller;
		}

		public async Task<Seller> GetSellerProfile(int id)
		{
			return await _context.Sellers
				.Include(s => s.User)
				.FirstOrDefaultAsync(s => s.SellerId == id);
		}

		public async Task<List<Seller>> GetAllSellers()
		{
			return await _context.Sellers
				.Include(s => s.User)
				.ToListAsync();
		}
	}
}
