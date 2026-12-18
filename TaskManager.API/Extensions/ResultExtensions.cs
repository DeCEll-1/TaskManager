using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.Results;

namespace TaskManager.API.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<TValue>(
        this Result<TValue> result,
        int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
            return new ObjectResult(result.Value)
            {
                StatusCode = successStatusCode
            };

        return ToErrorActionResult(result.Error);
    }

    public static IActionResult ToNoContentResult(this Result result)
    {
        return result.IsSuccess
            ? new NoContentResult()
            : ToErrorActionResult(result.Error);
    }

    public static IActionResult ToCreatedAtActionResult<TValue>(
        this Result<TValue> result,
        string actionName,
        object routeValues)
    {
        if (result.IsSuccess)
            return new CreatedAtActionResult(actionName, null, routeValues, result.Value);

        return ToErrorActionResult(result.Error);
    }

    private static IActionResult ToErrorActionResult(Error error)
    {
        int statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(new
        {
            code = error.Code,
            message = error.Message
        })
        {
            StatusCode = statusCode
        };
    }
}
