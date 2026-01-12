namespace RabbitMqOrderService.API.Contracts.Publishers
{
	public sealed record OrderUpdatedIntegrationEvent(Guid Id, string NewName);
}
