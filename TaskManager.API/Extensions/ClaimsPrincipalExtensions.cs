using System.Security.Claims;
using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;

namespace TaskManager.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        string? rawId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (!Guid.TryParse(rawId, out Guid userId))
        {
            throw new TaskManager.Application.Exceptions.Auth.UnauthorizedException(AuthErrorCodes.InvalidCredentials, AuthErrorMessages.InvalidCredentials);
        }

        return userId;
    }
}
