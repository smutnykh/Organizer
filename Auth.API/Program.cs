using Auth.API.DataAccessLayer;
using Auth.API.DataAccessLayer.Entities;
using Auth.API.DataAccessLayer.Interfaces;
using Auth.API.DataAccessLayer.Repositories;
using Auth.API.DTOs;
using Auth.API.FluentValidators.OrganizerUser;
using Auth.API.FluentValidators.RefreshToken;
using Auth.API.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AuthDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("WebApiContextConnection")));

builder.Services.AddIdentity<OrganizerUser, IdentityRole>(
	options =>
	{
		options.User.RequireUniqueEmail = true;
		options.Password.RequireDigit = false;
		options.Password.RequireLowercase = false;
		options.Password.RequireUppercase = false;
		options.Password.RequireNonAlphanumeric = false;
		options.Password.RequiredLength = 6;
	})
	.AddEntityFrameworkStores<AuthDbContext>();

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

builder.Services.AddScoped<IOrganizerUserRepository, OrganizerUserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<TokenService>();

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<IValidator<OrganizerUserRegisterDTO>, OrganizerUserRegisterValidator>();
builder.Services.AddScoped<IValidator<OrganizerUserLoginDTO>, OrganizerUserLoginValidator>();
builder.Services.AddScoped<IValidator<RefreshTokenDTO>, RefreshTokenValidator>();

//Configure jwt and cookies
//byte[] key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

//builder.Services.AddAuthentication()
//	.AddJwtBearer(options =>
//	{
//		options.TokenValidationParameters = new TokenValidationParameters
//		{
//			ValidIssuer = builder.Configuration["Jwt:Issuer"],
//			IssuerSigningKey = new SymmetricSecurityKey(key),
//			ValidateIssuer = true,
//			ValidateAudience = true,
//			ValidateLifetime = true,
//			ValidateIssuerSigningKey = true
//		};
//	});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCors("AllowOrigin");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
