using MediatR;
using RabbitMqOrderService.API.Contracts.Publishers;
using RabbitMqOrderService.API.Infrastructure.Messaging.RabbitMq;

namespace RabbitMqOrderService.API.Application.Orders.Commands.UpdateOrder
{
	public sealed class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
	{
		//private readonly OrdersDbContext _db;
		private readonly RabbitMqPublisher _publisher;

		public UpdateOrderCommandHandler(
			//OrdersDbContext db,
			RabbitMqPublisher publisher
		)
		{
			//_db = db;
			_publisher = publisher;
		}

		public async Task Handle(UpdateOrderCommand command, CancellationToken ct)
		{
			//Update order
			//_db.Update(order);
			//await _db.SaveChangesAsync(ct);

			var integrationEvent = new OrderUpdatedIntegrationEvent(command.Id, command.NewName);

			await _publisher.PublishAsync("order.updated", null, integrationEvent);
		}
	}
}
