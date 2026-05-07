using InnovateTaskManager.WebPages.Exceptions;

namespace InnovateTaskManager.WebPages.Middleware;

public sealed class WebExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WebExceptionHandlingMiddleware> _logger;

    public WebExceptionHandlingMiddleware(RequestDelegate next, ILogger<WebExceptionHandlingMiddleware> logger)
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
        catch (WebClientException ex)
        {
            _logger.LogWarning(ex, "Handled web client error for {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Items["FriendlyError"] = ex.Message;
            context.Response.Redirect($"/Home/Error?message={Uri.EscapeDataString(ex.Message)}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled web error for {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.Redirect("/Home/Error?message=Unexpected error occurred. Please try again later.");
        }
    }
}
