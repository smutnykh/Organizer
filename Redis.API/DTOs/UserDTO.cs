namespace Redis.API.DTOs
{
	public class UserDTO
	{
		public short Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Gender { get; set; }
		public string Country { get; set; }
		public string IpAddress { get; set; }
	}
}
