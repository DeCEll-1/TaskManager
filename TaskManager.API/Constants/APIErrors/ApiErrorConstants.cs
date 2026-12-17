using System.Net;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Exceptions.Auth;
using TaskManager.Domain.Exceptions;

namespace TaskManager.API.Constants.APIErrors;

public static class ApiErrorConstants
{
    public static readonly APIHttpError ValidationError = new(
        HttpStatusCode.BadRequest,
        nameof(HttpStatusCode.BadRequest),
        "One or more validation errors occurred.");

    public static readonly APIHttpError Unauthorized = new(
        HttpStatusCode.Unauthorized,
        nameof(HttpStatusCode.Unauthorized),
        "Authentication is required to access this resource.");

    public static readonly APIHttpError Forbidden = new(
        HttpStatusCode.Forbidden,
        nameof(HttpStatusCode.Forbidden),
        "You do not have permission to perform this action.");

    public static readonly APIHttpError NotFound = new(
        HttpStatusCode.NotFound,
        nameof(HttpStatusCode.NotFound),
        "The requested resource was not found.");

    public static readonly APIHttpError Conflict = new(
        HttpStatusCode.Conflict,
        nameof(HttpStatusCode.Conflict),
        "A conflict occurred with the current state of the resource.");

    public static readonly APIHttpError BadRequest = new(
        HttpStatusCode.BadRequest,
        nameof(HttpStatusCode.BadRequest),
        "The request was invalid.");

    public static readonly APIHttpError InternalServerError = new(
        HttpStatusCode.InternalServerError,
        nameof(HttpStatusCode.InternalServerError),
        "An unexpected error occurred.");

    public static readonly IReadOnlyDictionary<Type, APIHttpError> ExceptionMappings =
    new Dictionary<Type, APIHttpError>
    {
        // Application Exceptions
        [typeof(ConflictException)] = Conflict,
        [typeof(UnauthorizedException)] = Unauthorized,
        [typeof(ForbiddenException)] = Forbidden,
        [typeof(NotFoundException)] = NotFound,

        // Domain Exceptions
        [typeof(InvalidEntityStateException)] = BadRequest,
        [typeof(InvalidUserException)] = BadRequest,
        [typeof(InvalidUserTaskException)] = BadRequest
    };
}
