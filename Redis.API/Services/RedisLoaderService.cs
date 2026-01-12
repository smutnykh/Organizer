using StackExchange.Redis;
using System.Text.Json;

namespace Redis.API.Services
{
	public class RedisLoaderService
	{
		private readonly IConnectionMultiplexer _redis;

		public RedisLoaderService(IConnectionMultiplexer redis)
		{
			_redis = redis;
		}

		public async Task<Dictionary<string, T>> LoadAllDataAsync<T>(string pattern = "*")
		{
			var db = _redis.GetDatabase();
			var server = _redis.GetServer(_redis.GetEndPoints().First());

			var result = new Dictionary<string, T>();

			await foreach (var key in server.KeysAsync(pattern: pattern))
			{
				// Note: need this because redis automatically wraps my string data with hash data
				// and creating some keys like redis-api:user:1:expires with some metadata
				var hashEntries = await db.HashGetAllAsync(key);

				// Note: record stores in key named "data"
				var value = hashEntries.Where( x => x.Name == "data").Single().Value;

				if (value.IsNullOrEmpty)
					continue;

				result[key] = JsonSerializer.Deserialize<T>(value);
			}

			return result;
		}

		public async Task ClearDataAsync()
		{
			var db = _redis.GetDatabase();
			var server = _redis.GetServer(_redis.GetEndPoints().First());

			await server.FlushAllDatabasesAsync();
		}
	}
}
