using Microsoft.AspNetCore.SignalR;
using RabbitMqOrderService.API.Contracts.Consumers;
using RabbitMqOrderService.API.Hubs;

namespace RabbitMqOrderService.API.Infrastructure.Messaging.RabbitMq.Consumers
{
	public sealed class CustomerUpdatedConsumer
	: RabbitMqConsumerBase<CustomerUpdatedIntegrationEvent>
	{
		//private readonly OrdersDbContext _db;
		private readonly IHubContext<NotificationsHub> _hubContext;

		public CustomerUpdatedConsumer(
			RabbitMqConnection conn,
			//OrdersDbContext db,
			IHubContext<NotificationsHub> hubContext
		)
			: base(conn, "customer.updated.order_service")
		{
			//_db = db;
			_hubContext = hubContext;
		}

		protected override async Task HandleEventAsync(CustomerUpdatedIntegrationEvent e, CancellationToken ct)
		{
			//Update customer address in orders
			//var orders = _db.Orders.Where(o => o.CustomerId == evt.CustomerId);
			//foreach (var order in orders)
			//	order.UpdateAddress(evt.Street, evt.City, evt.Country);

			//await _db.SaveChangesAsync(ct);

			// Note: in production code you should consider waht clients should receive the notfication
			await _hubContext.Clients.All.SendAsync("customerUpdatedConsumed", $"Order service consumed customer update with id:{e.Id} {DateTime.Now}");
		}
	}
}
