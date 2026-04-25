using Client.Application.Models;

namespace Client.UI.ViewModels;

public sealed class TaskInfoViewModel
{
    public TaskInfoViewModel(TaskDetailsModel task, EmployeeDetailsModel? employee)
    {
        Title = task.Title;
        Description = string.IsNullOrWhiteSpace(task.Description) ? "No description" : task.Description;
        DueDateText = task.DueDate.HasValue ? task.DueDate.Value.ToString("d") : "No due date";
        CreatedText = task.CreatedAtUtc == default ? "-" : task.CreatedAtUtc.ToLocalTime().ToString("g");
        UpdatedText = task.UpdatedAtUtc == default ? "-" : task.UpdatedAtUtc.ToLocalTime().ToString("g");
        StatusName = TaskLists.GetStatusName(task.Status);
        PriorityName = TaskLists.GetPriorityName(task.Priority);
        EmployeeName = employee?.Name ?? task.EmployeeName;
        EmployeeAvatarUrl = employee?.AvatarUrl;
    }

    public string Title { get; }

    public string Description { get; }

    public string DueDateText { get; }

    public string CreatedText { get; }

    public string UpdatedText { get; }

    public string StatusName { get; }

    public string PriorityName { get; }

    public string EmployeeName { get; }

    public string? EmployeeAvatarUrl { get; }
}
