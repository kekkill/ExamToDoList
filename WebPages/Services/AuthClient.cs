using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public sealed class AuthClient : BaseApiClient, IAuthClient
{
    public AuthClient(HttpClient httpClient, ILogger<AuthClient> logger)
        : base(httpClient, logger)
    {
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        return PostAsync<LoginRequest, AuthResponse>("api/auth/login", request);
    }

    public Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        return PostAsync<RegisterRequest, RegisterResponse>("api/auth/register", request);
    }
}
