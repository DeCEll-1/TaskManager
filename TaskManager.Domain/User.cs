using System.Net.Mail;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Constants.ErrorCodes;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain;

public class User : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public User(string name, string email, string passwordHash) : base()
    {
        this.Name = name?.Trim() ?? "";
        this.Email = email?.Trim() ?? "";
        this.PasswordHash = passwordHash?.Trim() ?? "";
    }

    public static void Validate(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (string.IsNullOrWhiteSpace(user.Name))
            throw new InvalidUserException(UserErrorCodes.NameRequired, "User name is required.");

        string trimmedName = user.Name.Trim();
        if (trimmedName.Length < UserConstants.NameMinLength || trimmedName.Length > UserConstants.NameMaxLength)
            throw new InvalidUserException(
                UserErrorCodes.NameInvalidLength,
                $"User name must be between {UserConstants.NameMinLength} and {UserConstants.NameMaxLength} characters.");

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidUserException(UserErrorCodes.EmailRequired, "User email is required.");

        string trimmedEmail = user.Email.Trim();
        if (trimmedEmail.Length > UserConstants.EmailMaxLength || !IsValidEmail(trimmedEmail))
            throw new InvalidUserException(UserErrorCodes.EmailInvalid, "User email format is invalid.");

        if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length < UserConstants.PasswordHashMinLength)
            throw new InvalidUserException(UserErrorCodes.PasswordHashInvalid, "User password hash is invalid.");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email && address.Host.Contains('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
