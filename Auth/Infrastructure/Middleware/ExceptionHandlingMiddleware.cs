using System.Net;
using System.Text.Json;
using Auth.Domain.Exceptions;
using Auth.Dtos.Common;

namespace Auth.Infrastructure.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;

        var statusCode = HttpStatusCode.InternalServerError;
        var code = "internal_server_error";
        var message = "An unexpected server error occurred.";
        IReadOnlyCollection<string> details = Array.Empty<string>();

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = HttpStatusCode.BadRequest;
                code = "validation_error";
                message = validationException.Message;
                details = validationException.Details;
                break;

            case NotFoundException notFoundException:
                statusCode = HttpStatusCode.NotFound;
                code = "not_found";
                message = notFoundException.Message;
                break;

            case UnauthorizedAccessException unauthorizedException:
                statusCode = HttpStatusCode.Unauthorized;
                code = "unauthorized";
                message = unauthorizedException.Message;
                break;

            case BusinessException businessException:
                statusCode = HttpStatusCode.BadRequest;
                code = "business_error";
                message = businessException.Message;
                break;
        }

        if ((int)statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                traceId);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Handled exception with status code {StatusCode}. TraceId: {TraceId}",
                (int)statusCode,
                traceId);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ApiErrorResponse
        {
            Code = code,
            Message = message,
            Details = details,
            TraceId = traceId
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}