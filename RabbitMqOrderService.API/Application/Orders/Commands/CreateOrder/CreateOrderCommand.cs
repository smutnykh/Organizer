using MediatR;

namespace RabbitMqOrderService.API.Application.Orders.Commands.CreateOrder
{
	public sealed record CreateOrderCommand(Guid Id, string Name, int Amount) : IRequest;
}
