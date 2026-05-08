namespace Auth.Domain.Exceptions;

public sealed class ValidationException : Exception
{
    public ValidationException(string message, IEnumerable<string>? details = null)
        : base(message)
    {
        Details = details?.ToArray() ?? Array.Empty<string>();
    }

    public IReadOnlyCollection<string> Details { get; }
}