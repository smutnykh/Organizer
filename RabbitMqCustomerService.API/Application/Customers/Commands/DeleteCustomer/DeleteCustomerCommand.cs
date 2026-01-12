using MediatR;

namespace RabbitMqCustomerService.API.Application.Customers.Commands.DeleteCustomer
{
	public sealed record DeleteCustomerCommand(Guid Id) : IRequest;
}
