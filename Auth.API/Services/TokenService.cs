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

		private const int TOKEN_LIFETIME_MINUTES = 60;
		private const int REFRESH_TOKEN_LIFETIME_DAYS = 1;
		private readonly byte[] _secureKey;
		public TokenService(IConfiguration configuration)
		{
			_configuration = configuration;
			_secureKey = Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt")["Key"]);
		}

		public string GenerateToken(string userId, string username)
		{
			var tokenHandler = new JwtSecurityTokenHandler();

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
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(_secureKey), SecurityAlgorithms.HmacSha256)
			};

			var token = tokenHandler.CreateToken(tokenDescriptor);
			return tokenHandler.WriteToken(token);
		}

		public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
		{
			var tokenValidationParameters = new TokenValidationParameters
			{
				ValidateAudience = false,
				ValidateIssuer = true,
				ValidIssuer = _configuration.GetSection("Jwt")["Issuer"],
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				//Remove it
				ClockSkew = TimeSpan.Zero,
				IssuerSigningKey = new SymmetricSecurityKey(_secureKey)
			};

			var tokenHandler = new JwtSecurityTokenHandler();
			var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
			var jwtSecurityToken = securityToken as JwtSecurityToken;


			if (jwtSecurityToken == null
				|| !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
			{
				throw new SecurityTokenException("Invalid token");
			}

			return principal;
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
