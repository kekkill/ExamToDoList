using System.ComponentModel.DataAnnotations;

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
    public string? EmployeeName { get; set; }
}

public sealed class TaskEditModel
{
    public int Id { get; set; }

    [Required, StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Range(1, 5)]
    public int Status { get; set; } = 1;

    [Range(1, 5)]
    public int Priority { get; set; } = 2;

    [Required]
    public int EmployeeId { get; set; }
}

public sealed class TaskSearchFilter
{
    public string? Search { get; set; }
    public int? EmployeeId { get; set; }
    public int? Status { get; set; }
    public int? Priority { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public string SortBy { get; set; } = "dueDate";
    public bool SortDescending { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
