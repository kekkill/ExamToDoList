using System.Globalization;
using Client.Application.Models;
using Client.Resources;

namespace Client.UI.ViewModels;

public sealed class TaskInfoViewModel
{
    public TaskInfoViewModel(TaskDetailsModel task, EmployeeDetailsModel? employee)
    {
        Title = task.Title;

        Description = string.IsNullOrWhiteSpace(task.Description)
            ? Strings.Common_NoDescription
            : task.Description;

        DueDateText = task.DueDate.HasValue
            ? task.DueDate.Value.ToString("d", CultureInfo.CurrentCulture)
            : Strings.Common_NoDueDate;

        CreatedText = task.CreatedAtUtc == default
            ? "-"
            : task.CreatedAtUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);

        UpdatedText = task.UpdatedAtUtc == default
            ? "-"
            : task.UpdatedAtUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);

        StatusName = TaskLists.GetStatusName(task.Status);
        PriorityName = TaskLists.GetPriorityName(task.Priority);
        EmployeeName = employee?.Name ?? task.EmployeeName;
        EmployeeAvatarSource = employee?.AvatarBytes is { Length: > 0 } avatarBytes
            ? avatarBytes
            : employee?.AvatarUrl;
    }

    public string Title { get; }

    public string Description { get; }

    public string DueDateText { get; }

    public string CreatedText { get; }

    public string UpdatedText { get; }

    public string StatusName { get; }

    public string PriorityName { get; }

    public string EmployeeName { get; }

    public object? EmployeeAvatarSource { get; }
}
