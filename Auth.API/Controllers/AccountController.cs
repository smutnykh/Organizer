using Auth.API.DataAccessLayer.Entities;
using Auth.API.DataAccessLayer.Interfaces;
using Auth.API.DTOs;
using Auth.API.Services;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class AccountController : ControllerBase
	{
		private readonly IMapper _mapper;
		private readonly IValidator<OrganizerUserLoginDTO> _loginValidator;
		private readonly IValidator<OrganizerUserRegisterDTO> _registrationValidator;
		private readonly IValidator<RefreshTokenDTO> _refreshtokenValidator;

		private readonly TokenService _tokenService;
		private readonly UserService _userService;

		private readonly IOrganizerUserRepository _organizerUserRepository;

		public AccountController(
			IMapper mapper,
			IValidator<OrganizerUserLoginDTO> loginValidator,
			IValidator<OrganizerUserRegisterDTO> registrationValidator,
			IValidator<RefreshTokenDTO> refreshTokenValidator,
			TokenService tokenService,
			UserService userService,
			IOrganizerUserRepository organizerUserRepository)
		{
			_mapper = mapper;
			_loginValidator = loginValidator;
			_registrationValidator = registrationValidator;
			_refreshtokenValidator = refreshTokenValidator;
			_tokenService = tokenService;
			_userService = userService;
			_organizerUserRepository = organizerUserRepository;
		}

		[HttpPost]
		[Route("register")]
		public async Task<IActionResult> Register([FromForm] OrganizerUserRegisterDTO dto)
		{
			var validationResult = await _registrationValidator.ValidateAsync(dto);

			if (!validationResult.IsValid)
				return BadRequest(validationResult.ToDictionary());

			var user = _mapper.Map<OrganizerUser>(dto);

			var userResult = await _userService.RegisterUserAsync(user, dto.Password, "user");

			return !userResult.Succeeded ? BadRequest(userResult.Errors.Select(x => x.Description)) : StatusCode(201);
		}

		[HttpPost]
		[Route("login")]
		public async Task<IActionResult> Login([FromForm] OrganizerUserLoginDTO dto)
		{
			var validationResult = await _loginValidator.ValidateAsync(dto);

			if (!validationResult.IsValid)
				return BadRequest(validationResult.ToDictionary());

			var user = await _organizerUserRepository.GetUserByUsernameAsync(dto.Username);

			if (user is null)
				return BadRequest("Wrong username or password");

			var logInResult = await _userService.LoginUserAsync(dto.Username, dto.Password);

			if (!logInResult.Succeeded)
				return BadRequest("Wrong username or password");

			var token = _tokenService.GenerateToken(user.Id, dto.Username);
			var refreshToken = _tokenService.GenerateRefreshToken();

			user.RefreshToken = refreshToken;
			user.RefreshTokenExpireAt = DateTime.UtcNow.AddDays(_tokenService.GetRefreshTokenLifetimeDays());
			await _organizerUserRepository.UpdateAsync(user);

			return Ok(new { token, refreshToken });
		}

		// To do: Implement logout (it is stateless, so delete tokens from client is enough)

		[HttpPost]
		[Route("refresh-token")]
		public async Task<IActionResult> RefreshToken(RefreshTokenDTO dto)
		{
			var validationResult = await _refreshtokenValidator.ValidateAsync(dto);

			if (!validationResult.IsValid)
				return BadRequest(validationResult.ToDictionary());

			var principal = _tokenService.GetPrincipalFromToken(dto.Token);
			var username = principal.Identity.Name;

			var user = await _organizerUserRepository.GetUserByUsernameAsync(username);

			if (user is null
				|| user.RefreshToken is null
				|| user.RefreshToken != dto.RefreshToken
				|| user.RefreshTokenExpireAt <= DateTime.UtcNow)
			{
				return BadRequest("Invalid refresh token");
			}

			var token = _tokenService.GenerateToken(user.Id, username);
			var refreshToken = _tokenService.GenerateRefreshToken();

			user.RefreshToken = refreshToken;
			user.RefreshTokenExpireAt = DateTime.UtcNow.AddDays(_tokenService.GetRefreshTokenLifetimeDays());
			await _organizerUserRepository.UpdateAsync(user);

			return Ok(new { token, refreshToken });
		}

		[HttpGet]
		[Route("me")]
		public async Task<IActionResult> GetAuthUser(string token)
		{
			if (string.IsNullOrEmpty(token))
				return BadRequest("Invalid token");

			var principal = _tokenService.GetPrincipalFromToken(token, true);
			var username = principal.Identity.Name;

			var user = await _organizerUserRepository.GetUserByUsernameAsync(username);

			var userDTO = _mapper.Map<OrganizerUserDTO>(user);
			return Ok(userDTO);
		}
	}
}
