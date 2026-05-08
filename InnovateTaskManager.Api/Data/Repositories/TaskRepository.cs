using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Dtos.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _dbContext;

    public TaskRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyCollection<EmployeeTask> Items, int TotalCount)> SearchAsync(TaskSearchDto request)
    {
        IQueryable<EmployeeTask> query = _dbContext.EmployeeTasks
            .AsNoTracking()
            .Include(x => x.Employee);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(x =>
                EF.Functions.Like(x.Title, $"%{search}%") ||
                (x.Description != null && EF.Functions.Like(x.Description, $"%{search}%")));
        }

        if (request.EmployeeId.HasValue)
        {
            query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(x => x.Status == request.Status.Value);
        }

        if (request.Priority.HasValue)
        {
            query = query.Where(x => x.Priority == request.Priority.Value);
        }

        if (request.DueDateFrom.HasValue)
        {
            query = query.Where(x => x.DueDate >= request.DueDateFrom.Value.Date);
        }

        if (request.DueDateTo.HasValue)
        {
            query = query.Where(x => x.DueDate <= request.DueDateTo.Value.Date);
        }

        query = ApplySorting(query, request);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<EmployeeTask?> GetByIdAsync(int id)
    {
        return _dbContext.EmployeeTasks
            .AsNoTracking()
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<EmployeeTask?> GetTrackedByIdAsync(int id)
    {
        return _dbContext.EmployeeTasks
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task AddAsync(EmployeeTask task)
    {
        return _dbContext.EmployeeTasks.AddAsync(task).AsTask();
    }

    public void Remove(EmployeeTask task)
    {
        _dbContext.EmployeeTasks.Remove(task);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private static IQueryable<EmployeeTask> ApplySorting(IQueryable<EmployeeTask> query, TaskSearchDto request)
    {
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        return (sortBy, request.SortDescending) switch
        {
            ("title", false) => query.OrderBy(x => x.Title),
            ("title", true) => query.OrderByDescending(x => x.Title),
            ("status", false) => query.OrderBy(x => x.Status).ThenBy(x => x.DueDate),
            ("status", true) => query.OrderByDescending(x => x.Status).ThenBy(x => x.DueDate),
            ("priority", false) => query.OrderBy(x => x.Priority).ThenBy(x => x.DueDate),
            ("priority", true) => query.OrderByDescending(x => x.Priority).ThenBy(x => x.DueDate),
            ("employee", false) => query.OrderBy(x => x.Employee!.Name).ThenBy(x => x.DueDate),
            ("employee", true) => query.OrderByDescending(x => x.Employee!.Name).ThenBy(x => x.DueDate),
            ("duedate", true) => query.OrderByDescending(x => x.DueDate).ThenBy(x => x.Title),
            _ => query.OrderBy(x => x.DueDate).ThenBy(x => x.Title)
        };
    }
}
