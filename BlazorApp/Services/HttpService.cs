using Microsoft.AspNetCore.Components;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;

namespace BlazorApp.Services
{
	public interface IHttpService
	{
		Task<T> GetAsync<T>(string url);
		Task<T> PostAsync<T>(string url, object payload);
		Task<T> PostFormAsync<T>(string url, HttpContent payload);
	}
	public class HttpService : IHttpService
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly NavigationManager _navigationManager;
		private readonly ILocalStorageService _localStorageService;

		public HttpService(
			IHttpClientFactory httpClientFactory,
			NavigationManager navigationManager,
			ILocalStorageService localStorageService)
		{
			_httpClientFactory = httpClientFactory;
			_navigationManager = navigationManager;
			_localStorageService = localStorageService;
		}

		public async Task<T> GetAsync<T>(string uri)
		{
			var request = new HttpRequestMessage(HttpMethod.Get, uri);

			return await SendAsync<T>(request);
		}

		public async Task<T> PostAsync<T>(string uri, object payload)
		{
			var request = new HttpRequestMessage(HttpMethod.Post, uri);
			request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

			return await SendAsync<T>(request);
		}

		public async Task<T> PostFormAsync<T>(string uri, HttpContent form)
		{
			var request = new HttpRequestMessage(HttpMethod.Post, uri);
			request.Content = form;

			return await SendAsync<T>(request);
		}

		public async Task<T> SendAsync<T>(HttpRequestMessage request)
		{
			var token = await _localStorageService.GetItemAsync<string>("access_token");
			if (!string.IsNullOrEmpty(token))
				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

			var client = _httpClientFactory.CreateClient("Organizer.Gateway");
			using var response = await client.SendAsync(request);

			// Question: not sure if we should handle redirection here
			if (response.StatusCode == HttpStatusCode.Unauthorized)
			{
				_navigationManager.NavigateTo("/login");
				return default;
			}

			if (!response.IsSuccessStatusCode)
			{
				var error = await response.Content.ReadAsStringAsync();
				throw new Exception(error);
			}

			if (response.StatusCode == HttpStatusCode.NoContent ||
				response.Content.Headers.ContentLength == 0)
			{
				return default;
			}

			return await response.Content.ReadFromJsonAsync<T>();
		}
	}
}
