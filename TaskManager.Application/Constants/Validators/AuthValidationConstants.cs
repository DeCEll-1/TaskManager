using TaskManager.Domain.Constants;

namespace TaskManager.Application.Constants.Validators;

public static class AuthValidationConstants
{
    public const int NameMinLength = UserConstants.NameMinLength;
    public const int NameMaxLength = UserConstants.NameMaxLength;
    public const int EmailMaxLength = UserConstants.EmailMaxLength;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;
}
