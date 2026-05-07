namespace InnovateTaskManager.WebPages.Services;

public interface ISessionService
{
    bool IsAuthenticated { get; }

    string? AccessToken { get; }

    string? Email { get; }

    string? Role { get; }

    int? EmployeeId { get; }
}
