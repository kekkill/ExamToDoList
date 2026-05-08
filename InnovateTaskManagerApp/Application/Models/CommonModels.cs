namespace Client.Application.Models;

public sealed class ApiErrorModel
{
    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public IReadOnlyCollection<string> Details { get; set; } = Array.Empty<string>();

    public string TraceId { get; set; } = string.Empty;
}

public sealed class PagedResultModel<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}

public sealed class EmployeeLookupModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public byte[]? AvatarBytes { get; set; }

    public override string ToString() => Name;
}

public sealed class LookupItemModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public override string ToString() => Name;
}
