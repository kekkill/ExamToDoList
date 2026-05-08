namespace Api.Dtos.Common;

public sealed class ApiErrorResponse
{
    public string Code { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public IReadOnlyCollection<string> Details { get; init; } = Array.Empty<string>();

    public string TraceId { get; init; } = string.Empty;
}
