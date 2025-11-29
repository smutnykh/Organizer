using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Redis.API.Extensions
{
	public static class DistributedCacheExtensions
	{
		public static async Task SetRecordAsync<T>(
			this IDistributedCache cache, 
			string recordKey,
			T data,
			TimeSpan? absoluteExpiretime = null,
			TimeSpan? unusedExpireTime = null)
		{
			var options = new DistributedCacheEntryOptions
			{
				AbsoluteExpirationRelativeToNow = absoluteExpiretime ?? TimeSpan.FromMinutes(5),
				SlidingExpiration = unusedExpireTime ?? TimeSpan.FromMinutes(5)
			};

			var jsonData = JsonSerializer.Serialize(data);
			await cache.SetStringAsync(recordKey, jsonData, options);
		}

		public static async Task<T> GetRecordAsync<T>(this IDistributedCache cache, string recordKey)
		{
			var jsonData = await cache.GetStringAsync(recordKey);

			if (jsonData is null)
				return default(T);

			return JsonSerializer.Deserialize<T>(jsonData);
		}
	}
}
