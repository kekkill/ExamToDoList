namespace Api.Dtos.Tasks;

public sealed class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; } = 1;

    public int Priority { get; set; } = 2;

    public int EmployeeId { get; set; }
}

public sealed class UpdateTaskDto
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; }

    public int Priority { get; set; }

    public int EmployeeId { get; set; }
}

public sealed class TaskListItemDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime? DueDate { get; init; }

    public int Status { get; init; }

    public int Priority { get; init; }

    public int EmployeeId { get; init; }

    public string EmployeeName { get; init; } = string.Empty;
}

public sealed class TaskDetailsDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime? DueDate { get; init; }

    public int Status { get; init; }

    public int Priority { get; init; }

    public int EmployeeId { get; init; }

    public string EmployeeName { get; init; } = string.Empty;

    public DateTime CreatedAtUtc { get; init; }

    public DateTime UpdatedAtUtc { get; init; }
}

public sealed class TaskSearchDto
{
    public string? Search { get; set; }

    public int? EmployeeId { get; set; }

    public int? Status { get; set; }

    public int? Priority { get; set; }

    public DateTime? DueDateFrom { get; set; }

    public DateTime? DueDateTo { get; set; }

    public string? SortBy { get; set; } = "dueDate";

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}