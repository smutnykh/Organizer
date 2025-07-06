using Auth.API.DataAccessLayer.Entities;
using Auth.API.DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Auth.API.Services
{
	public class UserService
	{
		private readonly UserManager<OrganizerUser> _userManager;
		private readonly SignInManager<OrganizerUser> _signInManager;

		public UserService(UserManager<OrganizerUser> userManager, SignInManager<OrganizerUser> signInManager, IOrganizerUserRepository userRepository)
		{
			_userManager = userManager;
			_signInManager = signInManager;
		}

		public async Task<IdentityResult> RegisterUserAsync(OrganizerUser user, string password, string role)
		{
			var result = await _userManager.CreateAsync(user, password);
			if (!result.Succeeded)
				return result;

			return await _userManager.AddToRoleAsync(user, role);
		}

		public async Task<SignInResult> LoginUserAsync(string username, string password)
		{
			return await _signInManager.PasswordSignInAsync(username, password, true, true);
		}
	}
}
