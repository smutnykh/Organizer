using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models
{
	public class LoginRequest
	{
		[Required(ErrorMessage = "Username is required")]
		public string Username { get; set; }

		[Required(ErrorMessage = "Password is required")]
		[MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
		public string Password { get; set; }
	}
}
