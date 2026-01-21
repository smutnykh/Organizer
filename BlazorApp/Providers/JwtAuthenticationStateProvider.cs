using BlazorApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.JSInterop;


namespace BlazorApp.Providers
{
	public class JwtAuthenticationStateProvider : AuthenticationStateProvider
	{
		private readonly ILocalStorageService _localStorageService;

		public JwtAuthenticationStateProvider(ILocalStorageService localStorageService)
		{
			_localStorageService = localStorageService;
		}

		public override async Task<AuthenticationState> GetAuthenticationStateAsync()
		{
			var token = await _localStorageService.GetItemAsync<string>("access_token");
			if (string.IsNullOrEmpty(token))
				return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

			return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(token), "JwtAuth")));
		}

		private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
		{
			var payload = jwt.Split(".")[1];
			var jsonBytes = ParseBase64WithoutPadding(payload);
			var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
			return keyValuePairs!.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()!));
		}
		private byte[] ParseBase64WithoutPadding(string base64)
		{
			switch (base64.Length % 4)
			{
				case 2: base64 += "=="; break;
				case 3: base64 += "="; break;
			}
			return Convert.FromBase64String(base64);
		}

		public void NotifyAuthenticationState()
		{
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}
	}
}