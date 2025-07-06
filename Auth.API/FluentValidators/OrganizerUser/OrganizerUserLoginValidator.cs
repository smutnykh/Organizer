using Auth.API.DTOs;
using FluentValidation;

namespace Auth.API.FluentValidators.OrganizerUser
{
	public class OrganizerUserLoginValidator : AbstractValidator<OrganizerUserLoginDTO>
	{
		public OrganizerUserLoginValidator()
		{
			RuleFor(x => x.Username).NotNull().NotEmpty();
			RuleFor(x => x.Password).NotNull().NotEmpty();
		}
	}
}
