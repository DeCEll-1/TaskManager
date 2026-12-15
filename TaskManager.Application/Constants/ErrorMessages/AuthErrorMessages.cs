using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.Constants.ErrorMessages;

public static class AuthErrorMessages
{
    public const string EmailAlreadyExists = "Email is already registered.";
    public const string InvalidCredentials = "Invalid email or password.";
    public const string InvalidRefreshToken = "Invalid or expired refresh token.";
    public const string UserNotFound = "User not found.";
}
