namespace RabbitMqOrderService.API.Contracts.Consumers
{
	public sealed record CustomerUpdatedIntegrationEvent(Guid Id, string Street, string City, string Country);
}
