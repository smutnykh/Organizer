using Auth.API.DTOs;
using FluentValidation;

namespace Auth.API.FluentValidators.RefreshToken
{
	public class RefreshTokenValidator : AbstractValidator<RefreshTokenDTO>
	{
		public RefreshTokenValidator()
		{
			RuleFor(x => x.Token).NotNull().NotEmpty();
			RuleFor(x => x.RefreshToken).NotNull().NotEmpty();
		}
	}
}
