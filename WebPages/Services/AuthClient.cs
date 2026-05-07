using System.Net.Http.Json;
using System.Text.Json;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public sealed class AuthClient : IAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthClient> _logger;

    public AuthClient(HttpClient httpClient, ILogger<AuthClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
        PostAsync("api/auth/login", request, cancellationToken);

    public Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken) =>
        PostAsync("api/auth/register", request, cancellationToken);

    private async Task<AuthResponse> PostAsync<TRequest>(string url, TRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(url, request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new WebClientException(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken: cancellationToken);
        return payload ?? throw new WebClientException("Authentication service returned an empty response.");
    }

    private async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(text))
        {
            return "Authentication request failed.";
        }

        try
        {
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.TryGetProperty("message", out var message))
            {
                return message.GetString() ?? "Authentication request failed.";
            }
        }
        catch (JsonException ex)
        {
            _logger.LogDebug(ex, "Could not parse auth error payload");
        }

        return text;
    }
}
