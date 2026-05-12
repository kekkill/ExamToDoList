namespace Auth.Application.Interfaces;

public interface IAuthUnitOfWork
{
    Task ExecuteInTransactionAsync(Func<Task> action);
}