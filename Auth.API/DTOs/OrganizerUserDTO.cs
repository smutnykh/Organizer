namespace Auth.API.DTOs
{
	public record OrganizerUserDTO
	{
		public string Email { get; init; }

		public string Username { get; init; }

		public string FirstName { get; init; }

		public string LastName { get; init; }
	}
}
