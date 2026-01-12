using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RabbitMqCustomerService.API.Hubs;
using RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq;
using RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq.Consumers;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var configuration = builder.Configuration;
var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
var rabbitUser = configuration["RabbitMQ:User"] ?? "guest";
var rabbitPassword = configuration["RabbitMQ:Password"] ?? "guest";

//builder.Services.AddDbContext<OrdersDbContext>(options =>
//	options.UseSqlServer(configuration.GetConnectionString("OrdersDb")));

builder.Services.AddMediatR(cfg =>
{
	cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddSingleton(sp =>
	new RabbitMqConnection(rabbitHost, rabbitUser, rabbitPassword));


builder.Services.AddSignalR();

builder.Services.AddSingleton<RabbitMqPublisher>();

builder.Services.AddHostedService<OrderCreatedConsumer>();
builder.Services.AddHostedService<OrderUpdatedConsumer>();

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
		policy.WithOrigins("http://localhost:5173")
			  .AllowAnyMethod()
			  .AllowAnyHeader()
			  .AllowCredentials();
	});
});

var app = builder.Build();

// Specific settings for SignalR
app.UseCors("AllowOrigin");
app.MapHub<NotificationsHub>("/hubs/notifications")
	.RequireCors("AllowOrigin");

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
