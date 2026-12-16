using System.Net.Mail;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Constants.ErrorCodes;
using TaskManager.Domain.Constants.ErrorMessages;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    private User() { }

    public User(string name, string email, string passwordHash) : base()
    {
        this.Name = name?.Trim() ?? "";
        this.Email = NormaliseMail(email);
        this.PasswordHash = passwordHash?.Trim() ?? "";
        Validate(this);
    }

    public void UpdateProfile(string name, string email)
    {
        this.Name = name?.Trim() ?? string.Empty;
        this.Email = NormaliseMail(email);
        Validate(this);
        this.Touch();
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        this.PasswordHash = passwordHash?.Trim() ?? string.Empty;
        Validate(this);
        this.Touch();
    }

    public static void Validate(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (string.IsNullOrWhiteSpace(user.Name))
            throw new InvalidUserException(UserErrorCodes.NameRequired, UserErrorMessages.NameRequired);

        string trimmedName = user.Name.Trim();
        if (trimmedName.Length < UserConstants.NameMinLength || trimmedName.Length > UserConstants.NameMaxLength)
            throw new InvalidUserException(
                UserErrorCodes.NameInvalidLength,
                string.Format(UserErrorMessages.NameInvalidLength, UserConstants.NameMinLength, UserConstants.NameMaxLength));

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidUserException(UserErrorCodes.EmailRequired, UserErrorMessages.EmailRequired);

        string normalisedEmail = NormaliseMail(user.Email);
        if (normalisedEmail.Length > UserConstants.EmailMaxLength || !IsValidEmail(normalisedEmail))
            throw new InvalidUserException(UserErrorCodes.EmailInvalid, UserErrorMessages.EmailInvalid);

        if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length < UserConstants.PasswordHashMinLength)
            throw new InvalidUserException(UserErrorCodes.PasswordHashInvalid, UserErrorMessages.PasswordHashInvalid);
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

    public static string NormaliseMail(string email)
    {
        return email?.Trim()
            // as much as capital letters are in the specification for the local part of the mail
            // there isnt really much reasons to bother with that; and Local@domain.com and local@domain.com being different
            // can cause confusion
            .ToLowerInvariant()
            ?? string.Empty;
    }
}
