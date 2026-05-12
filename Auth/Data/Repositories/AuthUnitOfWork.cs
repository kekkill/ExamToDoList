using Auth.Application.Interfaces;

namespace Auth.Data.Repositories;

public sealed class AuthUnitOfWork : IAuthUnitOfWork
{
    private readonly AuthDbContext _dbContext;

    public AuthUnitOfWork(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            await action();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}