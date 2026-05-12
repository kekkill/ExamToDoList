using Auth.Domain.Entities;

namespace Auth.Application.Interfaces;

public interface IUserRepository
{
    Task<UserAccount?> GetByEmailAsync(string email);

    Task<bool> ExistsByEmailAsync(string email);

    Task<bool> ExistsByEmployeeIdAsync(int employeeId);

    Task AddAsync(UserAccount user);

    Task SaveChangesAsync();
}