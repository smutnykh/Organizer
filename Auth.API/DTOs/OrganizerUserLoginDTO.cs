namespace Auth.API.DTOs
{
	public record OrganizerUserLoginDTO
	{
		public string Username { get; set; }

		public string Password { get; set; }
	}
}
