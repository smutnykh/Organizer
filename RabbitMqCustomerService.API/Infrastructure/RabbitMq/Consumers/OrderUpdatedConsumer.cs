using Microsoft.AspNetCore.SignalR;
using RabbitMqCustomerService.API.Contracts.Consumers;
using RabbitMqCustomerService.API.Hubs;

namespace RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq.Consumers
{
	public sealed class OrderUpdatedConsumer
	: RabbitMqConsumerBase<OrderUpdatedIntegrationEvent>
	{
		//private readonly OrdersDbContext _db;
		private readonly IHubContext<NotificationsHub> _hubContext;

		public OrderUpdatedConsumer(
			RabbitMqConnection conn,
			//OrdersDbContext db,
			IHubContext<NotificationsHub> hubContext
		)
			: base(conn, "order.updated.customer_service")
		{
			//_db = db;
			_hubContext = hubContext;
		}

		protected override async Task HandleEventAsync(OrderUpdatedIntegrationEvent e, CancellationToken ct)
		{
			// Do some business logic like updating customers with orders
			//await _db.SaveChangesAsync(ct);

			// Note: in production code you should consider waht clients should receive the notfication
			await _hubContext.Clients.All.SendAsync("orderUpdatedConsumed", $"Customer service consumed order update with id:{e.Id} {DateTime.Now}");
		}
	}
}
