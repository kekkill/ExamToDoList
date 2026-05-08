namespace Client.Application.Interfaces;

public interface ISessionService
{
    string? AccessToken { get; }

    string? Email { get; }

    string? Role { get; }

    int? EmployeeId { get; }

    DateTime? ExpiresAtUtc { get; }

    bool IsAuthenticated { get; }

    void SetSession(
        string accessToken,
        string email,
        DateTime expiresAtUtc,
        string role,
        int? employeeId);

    void Clear();
}