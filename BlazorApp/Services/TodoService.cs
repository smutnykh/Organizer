using BlazorApp.Providers;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp.Services
{
	public interface ITodoService
	{
		Task CreateTodoAsync(string title);
	}

	public class TodoService : ITodoService
	{
		private readonly IHttpService _httpService;

		public TodoService(IHttpService httpService)
		{
			_httpService = httpService;
		}

		public async Task CreateTodoAsync(string title)
		{
			await _httpService.PostAsync<object>("todo-service/todos/create", new { title });
		}
	}
}
