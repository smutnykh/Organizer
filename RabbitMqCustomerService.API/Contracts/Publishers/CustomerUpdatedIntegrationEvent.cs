namespace RabbitMqCustomerService.API.Contracts.Publishers
{
	public sealed record CustomerUpdatedIntegrationEvent(Guid Id, string Street, string City, string Country);
}
