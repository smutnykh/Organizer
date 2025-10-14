namespace Auth.API.DTOs
{
	public record RefreshTokenDTO
	{
		public string Token { get; init; }
		public string RefreshToken { get; init; }
	}
}
