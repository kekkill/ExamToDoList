using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public interface IAuthClient
{
    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
}
