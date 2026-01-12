using MediatR;

namespace RabbitMqCustomerService.API.Application.Customers.Commands.UpdateCustomer
{
	public sealed record UpdateCustomerCommand(Guid Id, string Street, string City, string Country) : IRequest;
}
