using Microsoft.EntityFrameworkCore;
using ShopSphere.DTO;
using ShopSphere.Models;
using ShopSphere.Services.Interfaces;
using ShopSphere.Services.Implementation;

namespace ShopSphere.Services.Implementation
{
	public class UserService : IUserService
	{
		private readonly ShopShpereDbContext _context;

		public UserService(ShopShpereDbContext context)
		{
			_context = context;
		}

		// Register User
		public async Task<User> RegisterUser(UserRegisterDTO userDto)
		{
			var user = new User
			{
				Name = userDto.Name,
				UserName = userDto.UserName,
				Password = userDto.Password,
				Email = userDto.Email,
				Phone = userDto.Phone,
				Role = userDto.Role
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();

			return user;
		}

		// Login
		public async Task<User> Login(UserLoginDTO loginDto)
		{
			var user = await _context.Users
				.FirstOrDefaultAsync(u =>
					u.UserName == loginDto.UserName &&
					u.Password == loginDto.Password);

			return user;
		}

		// Get All Users
		public async Task<List<User>> GetAllUsers()
		{
			return await _context.Users.ToListAsync();
		}

		// Get User By Id
		public async Task<User> GetUserById(int id)
		{
			return await _context.Users.FindAsync(id);
		}
	}
}
