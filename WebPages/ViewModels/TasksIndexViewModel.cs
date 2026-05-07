using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.ViewModels;

public sealed class TasksIndexViewModel
{
    public TaskSearchModel Filter { get; set; } = new();

    public PagedResult<EmployeeTaskDto> Tasks { get; set; } = new();

    public IReadOnlyList<EmployeeDto> Employees { get; set; } = Array.Empty<EmployeeDto>();

    public bool IsWorkerMode { get; set; }
}
