namespace TaskManager.Domain.Constants.ErrorMessages;

public static class UserErrorMessages
{
    public const string NameRequired = "User name is required.";
    public const string NameInvalidLength = "User name must be between {0} and {1} characters.";
    public const string EmailRequired = "User email is required.";
    public const string EmailInvalid = "User email format is invalid.";
    public const string PasswordHashInvalid = "User password hash is invalid.";

}
