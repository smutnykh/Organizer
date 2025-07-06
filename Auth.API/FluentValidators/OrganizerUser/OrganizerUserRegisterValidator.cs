using Auth.API.DTOs;
using FluentValidation;

namespace Auth.API.FluentValidators.OrganizerUser
{
	public class OrganizerUserRegisterValidator : AbstractValidator<OrganizerUserRegisterDTO>
	{
		public OrganizerUserRegisterValidator()
		{
			RuleFor(x => x.Email).NotNull().NotEmpty().EmailAddress();
			RuleFor(x => x.Username).NotNull().NotEmpty();
			RuleFor(x => x.Password).NotNull().NotEmpty();
			RuleFor(x => x.FirstName).NotNull().NotEmpty().MaximumLength(50);
			RuleFor(x => x.LastName).NotNull().NotEmpty().MaximumLength(50);
		}
	}
}
