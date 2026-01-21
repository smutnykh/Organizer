using BlazorApp.Models;
using BlazorApp.Providers;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp.Services
{
	public interface IAuthenticationService
	{
		Task LoginAsync(string username, string password);
		Task LogoutAsync();
	}

	public class AuthenticationService : IAuthenticationService
	{
		private readonly IHttpService _httpService;
		private readonly NavigationManager _navigationManager;
		private readonly ILocalStorageService _localStorageService;
		private readonly JwtAuthenticationStateProvider _jwtAuthenticationStateProvider;

		public AuthenticationService(
			IHttpService httpService,
			NavigationManager navigationManager,
			ILocalStorageService localStorageService,
			AuthenticationStateProvider authenticationStateProvider
		)
		{
			_httpService = httpService;
			_navigationManager = navigationManager;
			_localStorageService = localStorageService;
			_jwtAuthenticationStateProvider = (JwtAuthenticationStateProvider)authenticationStateProvider;
		}

		public async Task LoginAsync(string username, string password)
		{
			var formData = new Dictionary<string, string>
			{
				{ "username", username },
				{ "password", password }
			};

			var content = new FormUrlEncodedContent(formData);

			var response = await _httpService.PostFormAsync<LoginResponse>("auth-service/account/login", content);
			await _localStorageService.SetItemAsync("access_token", response.Token);

			_jwtAuthenticationStateProvider.NotifyAuthenticationState();
		}

		public async Task LogoutAsync()
		{
			await _localStorageService.RemoveItemAsync("access_token");

			_jwtAuthenticationStateProvider.NotifyAuthenticationState();

			// Question: not sure if we should handle redirection here
			_navigationManager.NavigateTo("login");
		}
	}
}