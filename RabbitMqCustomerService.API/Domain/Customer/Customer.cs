namespace RabbitMqCustomerService.API.Domain.Customer
{
	public class Customer
	{
		public Guid Id { get; set; }
		public string Street { get; set; }
		public string City { get; set; }
		public string Country { get; set; }
	}
}
