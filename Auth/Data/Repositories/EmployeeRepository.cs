using Auth.Application.Interfaces;
using Auth.Domain.Entities;

namespace Auth.Data.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly AuthDbContext _dbContext;

    public EmployeeRepository(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Employee employee)
    {
        return _dbContext.Employees.AddAsync(employee).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}