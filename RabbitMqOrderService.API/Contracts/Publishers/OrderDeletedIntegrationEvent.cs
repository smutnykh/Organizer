namespace RabbitMqOrderService.API.Contracts.Publishers
{
	public sealed record OrderDeletedIntegrationEvent(Guid Id);
}
