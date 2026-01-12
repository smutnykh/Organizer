using System.Text.Json;
using System.Text;
using RabbitMQ.Client;

namespace RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq
{
	public class RabbitMqPublisher
	{
		private readonly RabbitMqConnection _connection;

		public RabbitMqPublisher(RabbitMqConnection connection)
		{
			_connection = connection;
		}

		public async Task PublishAsync(string exchange, string routingKey, object message)
		{
			var connection = await _connection.GetConnectionAsync();
			using var channel = await connection.CreateChannelAsync();
			var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
			await channel.BasicPublishAsync(exchange, routingKey, true, new BasicProperties(), body);
		}
	}
}
