using MediatR;
using RabbitMqOrderService.API.Contracts.Publishers;
using RabbitMqOrderService.API.Domain.Order;
using RabbitMqOrderService.API.Infrastructure.Messaging.RabbitMq;

namespace RabbitMqOrderService.API.Application.Orders.Commands.CreateOrder
{
	public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand>
	{
		//private readonly OrdersDbContext _db;
		private readonly RabbitMqPublisher _publisher;

		public CreateOrderCommandHandler(
			//OrdersDbContext db,
			RabbitMqPublisher publisher
		)
		{
			//_db = db;
			_publisher = publisher;
		}

		public async Task Handle(CreateOrderCommand command, CancellationToken ct)
		{
			var order = new Order()
			{
				Id = command.Id,
				Name = command.Name,
				Amount = command.Amount
			};

			//_db.Orders.Add(order);
			//await _db.SaveChangesAsync(ct);

			var integrationEvent = new OrderCreatedIntegrationEvent(order.Id, order.Name, order.Amount);

			await _publisher.PublishAsync("order.events", "order.created", integrationEvent);
		}
	}
}
