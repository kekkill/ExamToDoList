using Client.Resources;

namespace Client.Application.Models;

public static class TaskLists
{
    public static IReadOnlyCollection<LookupItemModel> Statuses =>
        new[]
        {
            new LookupItemModel { Id = 1, Name = Strings.TaskStatus_Pending },
            new LookupItemModel { Id = 2, Name = Strings.TaskStatus_InProgress },
            new LookupItemModel { Id = 3, Name = Strings.TaskStatus_Completed }
        };

    public static IReadOnlyCollection<LookupItemModel> Priorities =>
        new[]
        {
            new LookupItemModel { Id = 1, Name = Strings.TaskPriority_Low },
            new LookupItemModel { Id = 2, Name = Strings.TaskPriority_Medium },
            new LookupItemModel { Id = 3, Name = Strings.TaskPriority_High }
        };

    public static string GetStatusName(int status)
    {
        return status switch
        {
            1 => Strings.TaskStatus_Pending,
            2 => Strings.TaskStatus_InProgress,
            3 => Strings.TaskStatus_Completed,
            _ => status.ToString()
        };
    }

    public static string GetPriorityName(int priority)
    {
        return priority switch
        {
            1 => Strings.TaskPriority_Low,
            2 => Strings.TaskPriority_Medium,
            3 => Strings.TaskPriority_High,
            _ => priority.ToString()
        };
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
