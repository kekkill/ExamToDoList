namespace InnovateTaskManager.WebPages.Models;

public sealed class EmployeeTaskDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; }

    public int Priority { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}

public sealed class TaskEditModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; } = 1;

    public int Priority { get; set; } = 2;

    public int EmployeeId { get; set; }
}

public sealed class TaskSearchModel
{
    public string? Search { get; set; }

    public int? EmployeeId { get; set; }

    public int? Status { get; set; }

    public int? Priority { get; set; }

    public DateTime? DueDateFrom { get; set; }

    public DateTime? DueDateTo { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
