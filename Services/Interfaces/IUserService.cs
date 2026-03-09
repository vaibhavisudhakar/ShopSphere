using ShopSphere.DTO;
using ShopSphere.Models;

namespace ShopSphere.Services.Interfaces
{
	public interface IUserService
	{
		Task<User> RegisterUser(UserRegisterDTO userDto);

		Task<User> Login(UserLoginDTO loginDto);

		Task<List<User>> GetAllUsers();

		Task<User> GetUserById(int id);
	}
}