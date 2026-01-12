using RabbitMQ.Client;

namespace RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq
{
	public sealed class RabbitMqConnection : IAsyncDisposable
	{
		private readonly ConnectionFactory _connectionFactory;
		private IConnection _connection;

		public RabbitMqConnection(string hostName, string userName, string password)
		{
			_connectionFactory = new ConnectionFactory()
			{
				HostName = hostName,
				UserName = userName,
				Password = password
			};
		}

		public async Task<IConnection> GetConnectionAsync()
		{
			if(_connection is null || !_connection.IsOpen)
				_connection = await _connectionFactory.CreateConnectionAsync();

			return _connection;
		}

		public async ValueTask DisposeAsync()
		{
			if (_connection.IsOpen)
				await _connection.CloseAsync();

			_connection.Dispose();
		}
	}
}
