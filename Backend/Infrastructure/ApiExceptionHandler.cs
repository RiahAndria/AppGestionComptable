using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Stage.Backend.Infrastructure;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            BadHttpRequestException =>
                (StatusCodes.Status400BadRequest, "Bad Request", "The request body is malformed or incomplete."),
            KeyNotFoundException =>
                (StatusCodes.Status404NotFound, "Not Found", "The requested resource was not found."),
            ArgumentException =>
                (StatusCodes.Status400BadRequest, "Bad Request", "The request is invalid."),
            InvalidOperationException =>
                (StatusCodes.Status409Conflict, "Conflict", "The request conflicts with the current state."),
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } =>
                (StatusCodes.Status409Conflict, "Conflict", "A user or role with the same unique value already exists."),
            PostgresException { SqlState: PostgresErrorCodes.CheckViolation or PostgresErrorCodes.InvalidTextRepresentation } =>
                (StatusCodes.Status400BadRequest, "Bad Request", "The request contains an invalid value."),
            _ => (0, string.Empty, string.Empty)
        };

        if (status == 0)
        {
            logger.LogError(exception, "Unhandled API exception.");
            return false;
        }

        logger.LogWarning(exception, "Handled API exception with status {StatusCode}.", status);
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        }, cancellationToken);
        return true;
    }
}
