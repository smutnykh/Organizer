namespace RabbitMqOrderService.API.Contracts.Publishers
{
	public sealed record OrderCreatedIntegrationEvent(Guid Id, string Name, int Amount);
}
