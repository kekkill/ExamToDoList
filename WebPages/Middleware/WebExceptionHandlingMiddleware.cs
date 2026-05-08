using InnovateTaskManager.WebPages.Exceptions;

namespace InnovateTaskManager.WebPages.Middleware;

public sealed class WebExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WebExceptionHandlingMiddleware> _logger;

    public WebExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<WebExceptionHandlingMiddleware> logger)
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
        catch (WebClientException exception)
        {
            _logger.LogWarning(
                exception,
                "Web client error for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            if (exception.StatusCode == StatusCodes.Status401Unauthorized)
            {
                context.Response.Redirect("/Auth/Login");
                return;
            }

            if (exception.StatusCode == StatusCodes.Status403Forbidden)
            {
                context.Response.Redirect("/Home/AccessDenied");
                return;
            }

            context.Response.Redirect($"/Home/Error?message={Uri.EscapeDataString(exception.Message)}");
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled web error for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Redirect("/Home/Error?message=Unexpected error occurred. Please try again later.");
        }
    }
}
