using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.ViewModels;

public sealed class EmployeesIndexViewModel
{
    public EmployeeSearchFilter Filter { get; set; } = new();
    public PagedResult<EmployeeDto> Employees { get; set; } = new();
}
