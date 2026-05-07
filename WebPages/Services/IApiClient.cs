using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public interface IApiClient
{
    Task<PagedResult<EmployeeDto>> SearchEmployeesAsync(EmployeeSearchFilter filter, CancellationToken cancellationToken);
    Task<EmployeeDto> GetEmployeeAsync(int id, CancellationToken cancellationToken);
    Task<EmployeeDto> CreateEmployeeAsync(EmployeeEditModel model, CancellationToken cancellationToken);
    Task<EmployeeDto> UpdateEmployeeAsync(EmployeeEditModel model, CancellationToken cancellationToken);
    Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken);
    Task UploadEmployeeAvatarAsync(int employeeId, IFormFile avatar, CancellationToken cancellationToken);
    Task<(byte[] Content, string ContentType)> GetEmployeeAvatarAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<EmployeeTaskDto>> SearchTasksAsync(TaskSearchFilter filter, CancellationToken cancellationToken);
    Task<EmployeeTaskDto> GetTaskAsync(int id, CancellationToken cancellationToken);
    Task<EmployeeTaskDto> CreateTaskAsync(TaskEditModel model, CancellationToken cancellationToken);
    Task<EmployeeTaskDto> UpdateTaskAsync(TaskEditModel model, CancellationToken cancellationToken);
    Task DeleteTaskAsync(int id, CancellationToken cancellationToken);
}
