using FluentValidation;
using TaskManager.Application.Constants.Validators;

namespace TaskManager.Application.DTOs.Auth.Validators;

public sealed class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(AuthValidationConstants.EmailMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(AuthValidationConstants.PasswordMinLength)
            .MaximumLength(AuthValidationConstants.PasswordMaxLength);
    }
}
