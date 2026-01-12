using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

namespace RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq
{
	public abstract class RabbitMqConsumerBase<TEvent> : BackgroundService
	{
		private readonly RabbitMqConnection _connection;
		private readonly string _queueName;

		protected RabbitMqConsumerBase(RabbitMqConnection connection, string queueName)
		{
			_connection = connection;
			_queueName = queueName;
		}

		protected abstract Task HandleEventAsync(TEvent evt, CancellationToken ct);

		protected override async Task ExecuteAsync(CancellationToken ct)
		{
			var connection = await _connection.GetConnectionAsync();
			var channel = await connection.CreateChannelAsync();
			var consumer = new AsyncEventingBasicConsumer(channel);

			consumer.ReceivedAsync += async (ch, ea) =>
			{
				try
				{
					var message = Encoding.UTF8.GetString(ea.Body.ToArray());
					var evt = JsonSerializer.Deserialize<TEvent>(
						message,
						new JsonSerializerOptions
						{
							PropertyNameCaseInsensitive = true
						});

					if (evt != null)
						await HandleEventAsync(evt, ct);

					await channel.BasicAckAsync(ea.DeliveryTag, false);
				}
				catch
				{
					// Could implement retry or DLQ
					await channel.BasicNackAsync(ea.DeliveryTag, false, true);
				}
			};

			await channel.BasicConsumeAsync(_queueName, false, consumer);
		}
	}
}
