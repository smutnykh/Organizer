using Microsoft.AspNetCore.SignalR;

namespace RabbitMqOrderService.API.Hubs
{
	public class NotificationsHub : Hub
	{
		// Note: this is a method for handling messages received from client side
		public async Task SendAsync(string message)
		{
		}
	}
}
