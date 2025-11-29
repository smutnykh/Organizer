using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Redis.API.DataAccessLayer.Entities;
using Redis.API.DataAccessLayer.Interfaces;
using Redis.API.DTOs;
using Redis.API.Extensions;
using Redis.API.Services;
using System.Diagnostics;

namespace Redis.API.Controllers
{
	[Authorize]
	[ApiController]
	[Route("[controller]")]
	public class DataController : ControllerBase
	{
		private readonly IMapper _mapper;
		private readonly IUserRepository _userRepository;
		private readonly IDistributedCache _distributedCache;

		private readonly RedisLoaderService _redisLoaderService;
		public DataController(
			IMapper mapper,
			IUserRepository userRepository,
			IDistributedCache distributedCache,
			RedisLoaderService redisLoaderService)
		{
			_mapper = mapper;
			_userRepository = userRepository;
			_distributedCache = distributedCache;
			_redisLoaderService = redisLoaderService;
		}

		[HttpGet]
		[Route("mssql")]
		public async Task<IActionResult> GetMsSqlData()
		{
			(_, var users) = await _userRepository.GetByPageAsync(100, 0);
			return Ok(_mapper.Map<List<UserDTO>>(users));
		}

		[HttpGet]
		[Route("redis")]
		public async Task<IActionResult> GetRedisData()
		{
			return Ok(await _redisLoaderService.LoadAllDataAsync<UserDTO>("redis-api:user:*"));
		}

		[HttpDelete]
		[Route("redis/clear")]
		public async Task<IActionResult> ClearRedisData()
		{
			await _redisLoaderService.ClearDataAsync();

			return Ok();
		}

		[HttpGet]
		[Route("load/{id}")]
		public async Task<IActionResult> LoadUser(short id)
		{
			var recordKey = $"user:{id}";

			var sw = Stopwatch.StartNew();
			var user = await _distributedCache.GetRecordAsync<User>(recordKey);
			sw.Stop();

			if (user is not null)
				return Ok(new { loadType = "Redis", ellapsedMs = sw.ElapsedMilliseconds });

			sw.Restart();
			user = await _userRepository.GetByIdAsync(id);

			if (user is null)
				return BadRequest("Wrong id. User not found.");

			sw.Stop();
			await _distributedCache.SetRecordAsync(recordKey, user);

			return Ok(new { loadType = "Ms Sql", ellapsedMs = sw.ElapsedMilliseconds });
		}
	}
}
