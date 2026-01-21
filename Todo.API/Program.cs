using Todo.API.Api.Endpoints;
using Todo.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("TodoContextConnection")));

builder.Services.AddMediatR(cfg =>
{
	cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowOrigin", policy =>
	{
		policy.AllowAnyMethod()
			  .AllowAnyHeader()
			  //Vue client
			  .WithOrigins("http://localhost:5173")
			  //Blazor app
			  .WithOrigins("https://localhost:7219");
	});
});

var app = builder.Build();

app.UseCors("AllowOrigin");

app.MapTodoEndpoints();

app.Run();
