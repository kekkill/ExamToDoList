using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public interface ITasksClient
{
    Task<PagedResult<EmployeeTaskDto>> SearchAsync(TaskSearchModel request);

    Task<EmployeeTaskDto> GetByIdAsync(int id);

    Task<EmployeeTaskDto> CreateAsync(TaskEditModel request);

    Task<EmployeeTaskDto> UpdateAsync(int id, TaskEditModel request);

    Task DeleteAsync(int id);
}
