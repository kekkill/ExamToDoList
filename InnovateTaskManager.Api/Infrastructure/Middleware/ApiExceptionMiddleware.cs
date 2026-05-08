using System.Net;
using System.Text.Json;
using Api.Domain.Exceptions;
using Api.Dtos.Common;

namespace Api.Infrastructure.Middleware;

public sealed class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(
        RequestDelegate next,
        ILogger<ApiExceptionMiddleware> logger)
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

        var (statusCode, code, message, details) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                "validation_error",
                validationException.Message,
                validationException.Details),

            NotFoundException notFoundException => (
                HttpStatusCode.NotFound,
                "not_found",
                notFoundException.Message,
                Array.Empty<string>()),

            UnauthorizedAccessException unauthorizedException => (
                HttpStatusCode.Unauthorized,
                "unauthorized",
                unauthorizedException.Message,
                Array.Empty<string>()),

            BusinessException businessException => (
                HttpStatusCode.BadRequest,
                "business_error",
                businessException.Message,
                Array.Empty<string>()),

            _ => (
                HttpStatusCode.InternalServerError,
                "internal_server_error",
                "An unexpected server error occurred.",
                Array.Empty<string>())
        };

        if ((int)statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);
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