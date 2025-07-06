using Microsoft.AspNetCore.Identity;

namespace Auth.API.DataAccessLayer.Entities
{
	public class OrganizerUser : IdentityUser
	{
		public string RefreshToken { get; set; }
		public DateTime RefreshTokenExpireAt { get; set; }
	}
}
