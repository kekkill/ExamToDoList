using Api.Domain.Entities;
using Api.Dtos.Employees;

namespace Api.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<(IReadOnlyCollection<Employee> Items, int TotalCount)> SearchAsync(EmployeeSearchDto request);

    Task<Employee?> GetByIdAsync(int id);

    Task<Employee?> GetByIdWithTasksAsync(int id);

    Task<Employee?> GetTrackedByIdAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task AddAsync(Employee employee);

    void Remove(Employee employee);

    Task SaveChangesAsync();
}
