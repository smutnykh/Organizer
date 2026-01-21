using System.Text.Json.Serialization;

namespace BlazorApp.Models
{
	public class LoginResponse()
	{
		[JsonPropertyName("token")]
		public string Token { get; set; }

		[JsonPropertyName("refreshToken")]
		public string RefreshToken { get; set; }
	}
}
