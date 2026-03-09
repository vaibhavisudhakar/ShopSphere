using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ShopSphere.Models;

public class User
{
    public int UserId {  get; set; }

	[Required]
	[StringLength(50, MinimumLength = 2)]
	public string Name { get; set; } = null!;

	[Required]
	[MaxLength(50)]
	public string UserName { get; set; }

    [Required(  ErrorMessage = "Enter valid password." )]
	[MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
	public string Password { get; set; }
   
	[Required]
	[EmailAddress(ErrorMessage = "enter correct emailAddress.")]
    public string Email { get; set; }=null!;

	[Phone] 
	[MaxLength(10)]
	public string Phone {  get; set; }= null!;

	public string Role { get; set; } = null!;
	public ICollection<Order> Orders { get; set; }   // 1 to many relationship because one user has many orders
	public ICollection<Notification> Notifications { get; set; } // 1 to many relationship because one user has many Notifications
	public ICollection<AuditLog> AuditLogs { get; set; }   // 1 to many relationship because one user has many AuditLog

	[JsonIgnore]
	public Seller Seller { get; set; } //1 to 1

}
