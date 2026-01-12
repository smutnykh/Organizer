namespace RabbitMqCustomerService.API.Contracts.Consumers
{
	public sealed record OrderUpdatedIntegrationEvent(Guid Id, string NewName);
}
