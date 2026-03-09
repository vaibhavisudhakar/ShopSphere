using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShopSphere.DTO;
using ShopSphere.Services;
using ShopSphere.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;



namespace ShopSphere.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{

		private readonly IUserService _userService;
		private readonly IConfiguration _configuration;

		public UserController(IUserService userService, IConfiguration configuration)
		{
			_userService = userService;
			_configuration = configuration;
		}

		// Register User
		[AllowAnonymous]
		[HttpPost("register")]
		public async Task<IActionResult> Register(UserRegisterDTO userDto)
		{
			var user = await _userService.RegisterUser(userDto);
			return Ok(user);
		}

		// Login User
		//[AllowAnonymous]
		//[HttpPost("login")]
		//public async Task<IActionResult> Login(UserLoginDTO loginDto)
		//{
		//	var user = await _userService.Login(loginDto);

		//	if (user == null)
		//	{
		//		return Unauthorized("Invalid username or password");
		//	}

		//	return Ok(user);
		//}

		[AllowAnonymous]
		[HttpPost("login")]
		public async Task<IActionResult> Login(UserLoginDTO loginDto)
		{
			var user = await _userService.Login(loginDto);

			if (user == null)
			{
				return Unauthorized("Invalid username or password");
			}

			var claims = new[]
			{
				new Claim(ClaimTypes.Name, user.UserName),
				new Claim(ClaimTypes.Role, user.Role)
			};

			var key = new SymmetricSecurityKey(
	Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));


			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				claims: claims,
				expires: DateTime.Now.AddHours(1),
				signingCredentials: creds);

			var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

			return Ok(new
			{

				Token = jwtToken
			});
		}




		// Get All Users (Admin only)
		[Authorize(Roles = "Admin")]
		[HttpGet("Admindata")]
		public async Task<IActionResult> GetAllUsers()
		{
			var users = await _userService.GetAllUsers();

			return Ok(new
			{
				message = "Admin access granted",
				data = users
			});
		}

		// Get User By Id
		[Authorize]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetUserById(int id)
		{
			var user = await _userService.GetUserById(id);

			if (user == null)
			{
				return NotFound("User not found");
			}

			return Ok(user);
		}
	}
}
