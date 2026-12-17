using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Domain.Constants.ErrorMessages;

public static class RefreshTokenErrorMessages
{
    public const string InvalidUser = "Token owner identifier cannot be empty.";
    public const string InvalidTokenHash = "Refresh token hash must be between {0} and {1} characters.";
    public const string InvalidExpiresAt = "Expiration timestamp is invalid or in the past.";
    public const string InvalidRevokedAt = "Revoked timestamp cannot be earlier than creation timestamp.";
}
