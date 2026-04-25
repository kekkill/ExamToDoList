using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserAccount?> GetByEmailAsync(string email)
    {
        var normalizedEmail = NormalizeEmail(email);

        return _dbContext.UserAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail);
    }

    public Task<bool> ExistsByEmailAsync(string email)
    {
        var normalizedEmail = NormalizeEmail(email);

        return _dbContext.UserAccounts
            .AsNoTracking()
            .AnyAsync(x => x.Email == normalizedEmail);
    }

    public Task<bool> ExistsByEmployeeIdAsync(int employeeId)
    {
        return _dbContext.UserAccounts
            .AsNoTracking()
            .AnyAsync(x => x.EmployeeId == employeeId);
    }

    public Task AddAsync(UserAccount user)
    {
        return _dbContext.UserAccounts.AddAsync(user).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}