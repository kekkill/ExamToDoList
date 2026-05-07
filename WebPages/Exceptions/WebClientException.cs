namespace InnovateTaskManager.WebPages.Exceptions;

public sealed class WebClientException : Exception
{
    public int? StatusCode { get; }

    public WebClientException(string message, int? statusCode = null) : base(message)
    {
        StatusCode = statusCode;
    }
}
