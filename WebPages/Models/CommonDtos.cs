namespace InnovateTaskManager.WebPages.Models;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => PageSize <= 0
        ? 0
        : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public static PagedResult<T> Empty(int page = 1, int pageSize = 10)
    {
        return new PagedResult<T>
        {
            Items = Array.Empty<T>(),
            Page = page,
            PageSize = pageSize,
            TotalCount = 0
        };
    }
}

public sealed class ApiErrorResponse
{
    public string? Code { get; set; }

    public string? Message { get; set; }

    public IReadOnlyList<string> Details { get; set; } = Array.Empty<string>();

    public string? TraceId { get; set; }
}
