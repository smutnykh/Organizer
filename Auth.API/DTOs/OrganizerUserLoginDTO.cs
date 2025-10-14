namespace Auth.API.DTOs
{
	public record OrganizerUserLoginDTO
	{
		public string Username { get; init; }

		public string Password { get; init; }
	}
}
