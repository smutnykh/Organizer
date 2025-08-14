namespace Auth.API.DTOs
{
	public record RefreshTokenDTO
	{
		public string Token { get; set; }
		public string RefreshToken { get; set; }
	}
}
