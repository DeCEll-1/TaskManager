using System.Net;
using System.Text.Json;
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
            _logger.LogError(ex, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);

            (HttpStatusCode statusCode, string code, string message) = MapException(ex);

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new
            {
                code,
                message,
                traceId = context.TraceIdentifier
            });

            await context.Response.WriteAsync(payload);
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
