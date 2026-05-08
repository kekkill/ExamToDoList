using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public interface IEmployeesClient
{
    Task<PagedResult<EmployeeDto>> SearchAsync(EmployeeSearchModel request);

    Task<IReadOnlyList<EmployeeDto>> GetLookupAsync();

    Task<EmployeeDto> GetByIdAsync(int id);

    Task<EmployeeDto> CreateAsync(EmployeeEditModel request);

    Task<EmployeeDto> UpdateAsync(int id, EmployeeEditModel request);

    Task DeleteAsync(int id);

    Task UploadAvatarAsync(int id, IFormFile file);

    Task<(byte[]? Content, string ContentType)> GetAvatarAsync(int id);
}
