using MediatR;

namespace RabbitMqOrderService.API.Application.Orders.Commands.DeleteOrder
{
	public sealed record DeleteOrderCommand(Guid Id) : IRequest;
}
