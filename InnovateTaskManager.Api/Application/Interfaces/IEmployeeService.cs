using Api.Dtos.Common;
using Api.Dtos.Employees;

namespace Api.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResultDto<EmployeeListItemDto>> SearchAsync(EmployeeSearchDto request);

    Task<EmployeeDetailsDto> GetByIdAsync(int id);

    Task<EmployeeDetailsDto> CreateAsync(CreateEmployeeDto request);

    Task<EmployeeDetailsDto> UpdateAsync(int id, UpdateEmployeeDto request);

    Task DeleteAsync(int id);

    Task UploadAvatarAsync(int id, byte[] content, string fileName, string contentType);

    Task<(byte[] Content, string ContentType)> GetAvatarAsync(int id);
}
