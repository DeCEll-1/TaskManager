using System.Net;
using TaskManager.API.Constants.APIErrors;
using TaskManager.Application.Exceptions;
using TaskManager.Domain.Exceptions;

namespace TaskManager.API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (ex is DomainException or TaskManagerApplicationException)
            {
                _logger.LogWarning(
                    ex,
                    "Handled domain/application exception while processing {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }
            else
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception while processing {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }

            (HttpStatusCode statusCode, string code, string message) = MapException(ex);

            context.Response.StatusCode = (int)statusCode;

            await context.Response.WriteAsJsonAsync(new
            {
                code,
                message,
                traceId = context.TraceIdentifier
            });
        }
    }

    private static APIHttpError MapException(Exception ex)
    {
        if (ApiErrorConstants.ExceptionMappings.TryGetValue(ex.GetType(), out var exactMatch))
        {
            return exactMatch;
        }

        if (ex is DomainException or TaskManagerApplicationException)
        {
            return ApiErrorConstants.BadRequest;
        }

        return ApiErrorConstants.InternalServerError;
    }
}
