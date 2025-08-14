using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateAudience = false,
			ValidateIssuer = true,
			//Fix issuer magic string
			ValidIssuer = "auth.api",
			ValidateLifetime = true,
			//Remove it
			ClockSkew = TimeSpan.Zero,
			ValidateIssuerSigningKey = true,
			//Fix key magic string
			// Signing keys are automatically fetched from Authority if it's OpenID compliant
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("UUUY8!bj[:<%wuB37$=2Qzr@K})eL;f+./AHX59D^V',"))
		};
	});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
