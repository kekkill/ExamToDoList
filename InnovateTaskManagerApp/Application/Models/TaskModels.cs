namespace Client.Application.Models;

public static class TaskLists
{
    public static IReadOnlyCollection<LookupItemModel> Statuses { get; } = new[]
    {
        new LookupItemModel { Id = 1, Name = "Pending" },
        new LookupItemModel { Id = 2, Name = "In progress" },
        new LookupItemModel { Id = 3, Name = "Completed" }
    };

    public static IReadOnlyCollection<LookupItemModel> Priorities { get; } = new[]
    {
        new LookupItemModel { Id = 1, Name = "Low" },
        new LookupItemModel { Id = 2, Name = "Medium" },
        new LookupItemModel { Id = 3, Name = "High" }
    };

    public static string GetStatusName(int status)
    {
        return Statuses.FirstOrDefault(x => x.Id == status)?.Name ?? status.ToString();
    }

    public static string GetPriorityName(int priority)
    {
        return Priorities.FirstOrDefault(x => x.Id == priority)?.Name ?? priority.ToString();
    }
}

public sealed class TaskListItemModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; }

    public string StatusName => TaskLists.GetStatusName(Status);

    public int Priority { get; set; }

    public string PriorityName => TaskLists.GetPriorityName(Priority);

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaskDetailsModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; }

    public string StatusName => TaskLists.GetStatusName(Status);

    public int Priority { get; set; }

    public string PriorityName => TaskLists.GetPriorityName(Priority);

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}

public sealed class SaveTaskModel
{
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

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 100;
}
