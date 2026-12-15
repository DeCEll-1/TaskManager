namespace TaskManager.Domain.Constants.ErrorCodes;

public static class UserErrorCodes
{
    public const string NameRequired = "USER_NAME_REQUIRED";
    public const string NameInvalidLength = "USER_NAME_INVALID_LENGTH";
    public const string EmailRequired = "USER_EMAIL_REQUIRED";
    public const string EmailInvalid = "USER_EMAIL_INVALID";
    public const string PasswordHashInvalid = "USER_PASSWORD_HASH_INVALID";
}
