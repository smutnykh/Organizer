using MediatR;
using RabbitMqOrderService.API.Contracts.Publishers;
using RabbitMqOrderService.API.Infrastructure.Messaging.RabbitMq;

namespace RabbitMqOrderService.API.Application.Orders.Commands.DeleteOrder
{
	public sealed class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand>
	{
		//private readonly OrdersDbContext _db;
		private readonly RabbitMqPublisher _publisher;

		public DeleteOrderCommandHandler(
			//OrdersDbContext db,
			RabbitMqPublisher publisher
		)
		{
			//_db = db;
			_publisher = publisher;
		}

		public async Task Handle(DeleteOrderCommand command, CancellationToken ct)
		{
			//Deleting order
			//_db.Revome(order);
			//await _db.SaveChangesAsync(ct);

			var integrationEvent = new OrderDeletedIntegrationEvent(command.Id);

			await _publisher.PublishAsync("order.events", "order.deleted", integrationEvent);
		}
	}
}
