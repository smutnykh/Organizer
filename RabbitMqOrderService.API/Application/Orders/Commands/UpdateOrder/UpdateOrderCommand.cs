using MediatR;

namespace RabbitMqOrderService.API.Application.Orders.Commands.UpdateOrder
{
	public sealed record UpdateOrderCommand(Guid Id, string NewName) : IRequest;
}
