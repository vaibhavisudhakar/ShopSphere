using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.DTO;
using ShopSphere.Services.Interfaces;

namespace ShopSphere.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SellerController : ControllerBase
	{
		private readonly ISellerService _sellerService;

		public SellerController(ISellerService sellerService)
		{
			_sellerService = sellerService;
		}

		[Authorize(Roles = "Seller")]
		[HttpPost("onboard")]
		public async Task<IActionResult> CreateSeller(SellerDTO dto)
		{
			var seller = await _sellerService.CreateSellerProfile(dto);

			return Ok(new
			{
				message = "Seller profile created",
				data = seller
			});
		}


		[Authorize(Roles = "Seller")]
		[HttpGet("profile/{id}")]
		public async Task<IActionResult> GetSellerProfile(int id)
		{
			var seller = await _sellerService.GetSellerProfile(id);

			if (seller == null)
			{
				return NotFound(new { message = "Seller not found" });
			}

			return Ok(new
			{
				message = "Seller profile fetched successfully",
				data = seller
			});
		}
	}
}
