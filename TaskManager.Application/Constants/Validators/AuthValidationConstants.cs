using TaskManager.Domain.Constants;

namespace TaskManager.Application.Constants.Validators;

public static class AuthValidationConstants
{
    public const int NameMinLength = UserConstants.NameMinLength;
    public const int NameMaxLength = UserConstants.NameMaxLength;
    public const int EmailMaxLength = UserConstants.EmailMaxLength;
    public const int PasswordMinLength = 8;
    // bcrypts haves a max byte limit of 72 bytes, and UTF characters take 2 bytes
    // because of that, limiting the length to 72 / 2 should be safe for bcrypt
    // this could be improved to check the length of the input in the api layer but
    // that shouldnt be necessary for this project
    public const int PasswordMaxLength = 36;
}
