namespace ShopSphere.DTO
{
	public class UserRegisterDTO
	{
		public int UserId { get; set; }
		public string Name { get; set; }
		public string UserName { get; set; } = null!;
		public string Password { get; set; } = null!;
		public string Email { get; set; } = null!;
		public string Phone { get; set; } = null!;
		public string Role { get; set; } = null!;
	}
}
