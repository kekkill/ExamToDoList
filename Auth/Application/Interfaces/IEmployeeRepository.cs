using Auth.Domain.Entities;

namespace Auth.Application.Interfaces;

public interface IEmployeeRepository
{
    Task AddAsync(Employee employee);

    Task SaveChangesAsync();
}