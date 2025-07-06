using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Auth.API.Services
{
	public class TokenService
	{
		private readonly IConfiguration _configuration;

		private const int TOKEN_LIFETIME_MINUTES = 30;
		private const int REFRESH_TOKEN_LIFETIME_DAYS = 1;

		public TokenService(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public string GenerateToken(string userId, string username)
		{
			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt")["Key"]);

			var claims = new List<Claim>
			{
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				new Claim(JwtRegisteredClaimNames.Sub, userId),
				new Claim(JwtRegisteredClaimNames.UniqueName, username)
			};

			var tokenDescriptor = new SecurityTokenDescriptor()
			{
				Issuer = _configuration.GetSection("Jwt")["Issuer"],
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.UtcNow.AddMinutes(TOKEN_LIFETIME_MINUTES),
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
			};

			var token = tokenHandler.CreateToken(tokenDescriptor);
			return tokenHandler.WriteToken(token);
		}

		public string GenerateRefreshToken()
		{
			return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
		}

		public int GetRefreshTokenLifetimeDays()
		{
			return REFRESH_TOKEN_LIFETIME_DAYS;
		}
	}
}
