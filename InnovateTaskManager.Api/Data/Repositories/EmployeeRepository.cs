using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Dtos.Employees;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyCollection<Employee> Items, int TotalCount)> SearchAsync(EmployeeSearchDto request)
    {
        IQueryable<Employee> query = _dbContext.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(x =>
                EF.Functions.Like(x.Name, $"%{search}%") ||
                EF.Functions.Like(x.Speciality, $"%{search}%"));
        }

        if (request.AgeFrom.HasValue)
        {
            query = query.Where(x => x.Age >= request.AgeFrom.Value);
        }

        if (request.AgeTo.HasValue)
        {
            query = query.Where(x => x.Age <= request.AgeTo.Value);
        }

        if (request.EmploymentDateFrom.HasValue)
        {
            query = query.Where(x => x.EmploymentDate >= request.EmploymentDateFrom.Value.Date);
        }

        if (request.EmploymentDateTo.HasValue)
        {
            query = query.Where(x => x.EmploymentDate <= request.EmploymentDateTo.Value.Date);
        }

        query = ApplySorting(query, request);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<Employee?> GetByIdAsync(int id)
    {
        return _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Employee?> GetByIdWithTasksAsync(int id)
    {
        return _dbContext.Employees
            .AsNoTracking()
            .Include(x => x.Tasks)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Employee?> GetTrackedByIdAsync(int id)
    {
        return _dbContext.Employees
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _dbContext.Employees.AnyAsync(x => x.Id == id);
    }

    public Task AddAsync(Employee employee)
    {
        return _dbContext.Employees.AddAsync(employee).AsTask();
    }

    public void Remove(Employee employee)
    {
        _dbContext.Employees.Remove(employee);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private static IQueryable<Employee> ApplySorting(IQueryable<Employee> query, EmployeeSearchDto request)
    {
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        return (sortBy, request.SortDescending) switch
        {
            ("age", false) => query.OrderBy(x => x.Age).ThenBy(x => x.Name),
            ("age", true) => query.OrderByDescending(x => x.Age).ThenBy(x => x.Name),
            ("speciality", false) => query.OrderBy(x => x.Speciality).ThenBy(x => x.Name),
            ("speciality", true) => query.OrderByDescending(x => x.Speciality).ThenBy(x => x.Name),
            ("employmentdate", false) => query.OrderBy(x => x.EmploymentDate).ThenBy(x => x.Name),
            ("employmentdate", true) => query.OrderByDescending(x => x.EmploymentDate).ThenBy(x => x.Name),
            ("name", true) => query.OrderByDescending(x => x.Name),
            _ => query.OrderBy(x => x.Name)
        };
    }
}
