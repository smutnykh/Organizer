using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Redis.API.DataAccessLayer;
using Redis.API.DataAccessLayer.Interfaces;
using Redis.API.DataAccessLayer.Repositories;
using Redis.API.Services;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<MsSqlContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("MsSqlContextConnection")));

builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = builder.Configuration.GetConnectionString("RedisCacheConnection");
	options.InstanceName = "redis-api:";
});

// Note: don't use in the production code. Used only to download all redis data for demo
builder.Services.AddSingleton<IConnectionMultiplexer>(
	ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisCacheConnection"))
);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateAudience = false,
			ValidateIssuer = true,
			ValidIssuer = builder.Configuration.GetSection("Jwt")["Issuer"],
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			// Signing keys are automatically fetched from Authority if it's OpenID compliant
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("Jwt")["Key"]))
		};
	});

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowOrigin", policy =>
	{
		policy.AllowAnyMethod()
			  .AllowAnyHeader()
			  .WithOrigins("http://localhost:5173");
	});
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<RedisLoaderService>();

builder.Services.AddAutoMapper(typeof(Program));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("AllowOrigin");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
