using Auth.Dtos.Employees;

namespace Auth.Application.Interfaces;

public interface IEmployeeClient
{
    Task<int> CreateAsync(CreateEmployeeForRegistrationRequestDto request);
}