namespace RabbitMqCustomerService.API.Contracts.Consumers
{
	public sealed record OrderCreatedIntegrationEvent(Guid Id, string Name, int Amount);
}
