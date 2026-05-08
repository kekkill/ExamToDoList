using Auth.Application.Interfaces;
using Auth.Dtos.Employees;
using Auth.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Auth.Infrastructure.Clients;

public sealed class EmployeeClient : IEmployeeClient
{
    private const string ApiKeyHeaderName = "X-Internal-Api-Key";

    private readonly HttpClient _httpClient;
    private readonly InternalServiceOptions _internalServiceOptions;

    public EmployeeClient(
        HttpClient httpClient,
        IOptions<InternalServiceOptions> internalServiceOptions)
    {
        _httpClient = httpClient;
        _internalServiceOptions = internalServiceOptions.Value;
    }

    public async Task<int> CreateAsync(CreateEmployeeForRegistrationRequestDto request)
    {
        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "api/internal/employees");

        httpRequest.Headers.Add(ApiKeyHeaderName, _internalServiceOptions.ApiKey);
        httpRequest.Content = JsonContent.Create(request);

        using var response = await _httpClient.SendAsync(httpRequest);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<CreateEmployeeForRegistrationResponseDto>();

        if (result is null)
        {
            throw new InvalidOperationException("Employee creation response is empty.");
        }

        return result.EmployeeId;
    }
}