using Client.Application.Interfaces;

namespace Client.Application.Services;

public sealed class SessionService : ISessionService
{
    public string? AccessToken { get; private set; }

    public string? Email { get; private set; }

    public string? Role { get; private set; }

    public int? EmployeeId { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(AccessToken)
        && ExpiresAtUtc.HasValue
        && ExpiresAtUtc.Value > DateTime.UtcNow;

    public void SetSession(
        string accessToken,
        string email,
        DateTime expiresAtUtc,
        string role,
        int? employeeId)
    {
        AccessToken = accessToken;
        Email = email;
        ExpiresAtUtc = expiresAtUtc;
        Role = role;
        EmployeeId = employeeId;
    }

    public void Clear()
    {
        AccessToken = null;
        Email = null;
        Role = null;
        EmployeeId = null;
        ExpiresAtUtc = null;
    }
}