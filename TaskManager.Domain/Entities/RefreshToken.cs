using System.Globalization;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Constants.ErrorCodes;
using TaskManager.Domain.Constants.ErrorMessages;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, DateTime expiresAt) : base()
    {
        UserId = userId;
        TokenHash = tokenHash?.Trim() ?? string.Empty;
        ExpiresAt = expiresAt;
        Validate(this);
    }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAt;

    public bool IsRevoked => RevokedAt.HasValue;

    public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);

    public void Revoke()
    {
        if (RevokedAt is null)
        {
            RevokedAt = TimeUtils.Now();
            Touch();
            Validate(this);
        }
    }

    public static void Validate(RefreshToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        Validate(token as BaseEntity);

        if (token.UserId == Guid.Empty)
            throw new InvalidRefreshTokenException(
                RefreshTokenErrorCodes.InvalidUser,
                RefreshTokenErrorMessages.InvalidUser);

        if (string.IsNullOrWhiteSpace(token.TokenHash) ||
            !token.TokenHash.Length.IsBetween(RefreshTokenConstants.TokenHashMinLength, RefreshTokenConstants.TokenHashMaxLength))
            throw new InvalidRefreshTokenException(
                RefreshTokenErrorCodes.InvalidTokenHash,
                string.Format(
                    CultureInfo.InvariantCulture,
                    RefreshTokenErrorMessages.InvalidTokenHash,
                    RefreshTokenConstants.TokenHashMinLength,
                    RefreshTokenConstants.TokenHashMaxLength));

        if (IsDateOutOfBounds(token.ExpiresAt) ||
            token.ExpiresAt <= token.CreatedAt)
            throw new InvalidRefreshTokenException(
                RefreshTokenErrorCodes.InvalidExpiresAt,
                RefreshTokenErrorMessages.InvalidExpiresAt);

        if (token.RevokedAt is not null &&
            (IsDateOutOfBounds(token.RevokedAt.Value) ||
             token.RevokedAt.Value < token.CreatedAt))
            throw new InvalidRefreshTokenException(
                RefreshTokenErrorCodes.InvalidRevokedAt,
                RefreshTokenErrorMessages.InvalidRevokedAt);
    }
}
