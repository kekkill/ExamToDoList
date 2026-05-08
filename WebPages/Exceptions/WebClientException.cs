namespace InnovateTaskManager.WebPages.Exceptions;

public sealed class WebClientException : Exception
{
    public WebClientException(string message, int? statusCode = null)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public int? StatusCode { get; }
}
