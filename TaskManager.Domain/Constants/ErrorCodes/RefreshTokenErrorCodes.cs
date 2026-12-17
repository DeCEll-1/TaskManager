using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Domain.Constants.ErrorCodes;

public static class RefreshTokenErrorCodes
{
    public const string InvalidUser = "REFRESH_TOKEN_INVALID_USER";
    public const string InvalidTokenHash = "REFRESH_TOKEN_INVALID_HASH";
    public const string InvalidExpiresAt = "REFRESH_TOKEN_INVALID_EXPIRES_AT";
    public const string InvalidRevokedAt = "REFRESH_TOKEN_INVALID_REVOKED_AT";
}
