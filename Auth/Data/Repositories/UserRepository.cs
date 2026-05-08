using Auth.Application.Interfaces;
using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.Data.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AuthDbContext _dbContext;

    public UserRepository(AuthDbContext dbContext)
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