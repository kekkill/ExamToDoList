using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public interface IAuthClient
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
}
