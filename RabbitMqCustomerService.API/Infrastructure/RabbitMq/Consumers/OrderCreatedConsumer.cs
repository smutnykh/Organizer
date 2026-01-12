using Microsoft.AspNetCore.SignalR;
using RabbitMqCustomerService.API.Contracts.Consumers;
using RabbitMqCustomerService.API.Hubs;

namespace RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq.Consumers
{
	public sealed class OrderCreatedConsumer
	: RabbitMqConsumerBase<OrderCreatedIntegrationEvent>
	{
		//private readonly OrdersDbContext _db;
		private readonly IHubContext<NotificationsHub> _hubContext;

		public OrderCreatedConsumer(
			RabbitMqConnection conn,
			//OrdersDbContext db,
			IHubContext<NotificationsHub> hubContext
		)
			: base(conn, "order.created.customer_service")
		{
			//_db = db;
			_hubContext = hubContext;
		}

		protected override async Task HandleEventAsync(OrderCreatedIntegrationEvent e, CancellationToken ct)
		{
			// Do some business logic like updating customers with orders
			//await _db.SaveChangesAsync(ct);

			// Note: in production code you should consider waht clients should receive the notfication
			await _hubContext.Clients.All.SendAsync("orderCreatedConsumed", $"Customer service consumed order creation with id:{e.Id} {DateTime.Now}");
		}
	}
}
