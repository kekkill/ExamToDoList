using Api.Domain.Entities;
using Api.Dtos.Tasks;

namespace Api.Application.Interfaces;

public interface ITaskRepository
{
    Task<(IReadOnlyCollection<EmployeeTask> Items, int TotalCount)> SearchAsync(TaskSearchDto request);

    Task<EmployeeTask?> GetByIdAsync(int id);

    Task<EmployeeTask?> GetTrackedByIdAsync(int id);

    Task AddAsync(EmployeeTask task);

    void Remove(EmployeeTask task);

    Task SaveChangesAsync();
}
