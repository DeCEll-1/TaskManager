using FluentValidation;
using TaskManager.Application.Constants.Validators;

namespace TaskManager.Application.DTOs.Auth.Validators;

public sealed class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(AuthValidationConstants.NameMinLength)
            .MaximumLength(AuthValidationConstants.NameMaxLength);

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
