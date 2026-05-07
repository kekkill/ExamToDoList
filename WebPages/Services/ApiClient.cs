using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public sealed class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public Task<PagedResult<EmployeeDto>> SearchEmployeesAsync(EmployeeSearchFilter filter, CancellationToken cancellationToken)
    {
        var query = new Dictionary<string, string?>
        {
            ["search"] = filter.Search,
            ["ageFrom"] = filter.AgeFrom?.ToString(),
            ["ageTo"] = filter.AgeTo?.ToString(),
            ["employmentDateFrom"] = filter.EmploymentDateFrom?.ToString("yyyy-MM-dd"),
            ["employmentDateTo"] = filter.EmploymentDateTo?.ToString("yyyy-MM-dd"),
            ["sortBy"] = filter.SortBy,
            ["sortDescending"] = filter.SortDescending.ToString(),
            ["page"] = filter.Page.ToString(),
            ["pageSize"] = filter.PageSize.ToString()
        };

        return GetAsync<PagedResult<EmployeeDto>>("api/employees" + BuildQuery(query), cancellationToken);
    }

    public Task<EmployeeDto> GetEmployeeAsync(int id, CancellationToken cancellationToken) =>
        GetAsync<EmployeeDto>($"api/employees/{id}", cancellationToken);

    public Task<EmployeeDto> CreateEmployeeAsync(EmployeeEditModel model, CancellationToken cancellationToken) =>
        PostAsync<EmployeeDto>("api/employees", new
        {
            model.Name,
            model.Age,
            model.Speciality,
            model.EmploymentDate
        }, cancellationToken);

    public Task<EmployeeDto> UpdateEmployeeAsync(EmployeeEditModel model, CancellationToken cancellationToken) =>
        PutAsync<EmployeeDto>($"api/employees/{model.Id}", new
        {
            model.Name,
            model.Age,
            model.Speciality,
            model.EmploymentDate
        }, cancellationToken);

    public Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken) =>
        DeleteAsync($"api/employees/{id}", cancellationToken);

    public async Task UploadEmployeeAvatarAsync(int employeeId, IFormFile avatar, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var content = new MultipartFormDataContent();
        await using var stream = avatar.OpenReadStream();
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(avatar.ContentType);
        content.Add(fileContent, "file", avatar.FileName);

        using var response = await _httpClient.PostAsync($"api/employees/{employeeId}/avatar", content, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<(byte[] Content, string ContentType)> GetEmployeeAvatarAsync(int id, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var response = await _httpClient.GetAsync($"api/employees/{id}/avatar", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        return (await response.Content.ReadAsByteArrayAsync(cancellationToken), contentType);
    }

    public Task<PagedResult<EmployeeTaskDto>> SearchTasksAsync(TaskSearchFilter filter, CancellationToken cancellationToken)
    {
        var query = new Dictionary<string, string?>
        {
            ["search"] = filter.Search,
            ["employeeId"] = filter.EmployeeId?.ToString(),
            ["status"] = filter.Status?.ToString(),
            ["priority"] = filter.Priority?.ToString(),
            ["dueDateFrom"] = filter.DueDateFrom?.ToString("yyyy-MM-dd"),
            ["dueDateTo"] = filter.DueDateTo?.ToString("yyyy-MM-dd"),
            ["sortBy"] = filter.SortBy,
            ["sortDescending"] = filter.SortDescending.ToString(),
            ["page"] = filter.Page.ToString(),
            ["pageSize"] = filter.PageSize.ToString()
        };

        return GetAsync<PagedResult<EmployeeTaskDto>>("api/tasks" + BuildQuery(query), cancellationToken);
    }

    public Task<EmployeeTaskDto> GetTaskAsync(int id, CancellationToken cancellationToken) =>
        GetAsync<EmployeeTaskDto>($"api/tasks/{id}", cancellationToken);

    public Task<EmployeeTaskDto> CreateTaskAsync(TaskEditModel model, CancellationToken cancellationToken) =>
        PostAsync<EmployeeTaskDto>("api/tasks", new
        {
            model.Title,
            model.Description,
            model.DueDate,
            model.Status,
            model.Priority,
            model.EmployeeId
        }, cancellationToken);

    public Task<EmployeeTaskDto> UpdateTaskAsync(TaskEditModel model, CancellationToken cancellationToken) =>
        PutAsync<EmployeeTaskDto>($"api/tasks/{model.Id}", new
        {
            model.Title,
            model.Description,
            model.DueDate,
            model.Status,
            model.Priority,
            model.EmployeeId
        }, cancellationToken);

    public Task DeleteTaskAsync(int id, CancellationToken cancellationToken) =>
        DeleteAsync($"api/tasks/{id}", cancellationToken);

    private async Task<T> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await ReadPayloadAsync<T>(response, cancellationToken);
    }

    private async Task<T> PostAsync<T>(string url, object payload, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await ReadPayloadAsync<T>(response, cancellationToken);
    }

    private async Task<T> PutAsync<T>(string url, object payload, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var response = await _httpClient.PutAsJsonAsync(url, payload, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await ReadPayloadAsync<T>(response, cancellationToken);
    }

    private async Task DeleteAsync(string url, CancellationToken cancellationToken)
    {
        await AddAuthorizationAsync();
        using var response = await _httpClient.DeleteAsync(url, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task<T> ReadPayloadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var payload = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
        return payload ?? throw new WebClientException("The API returned an empty response.");
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new WebClientException("Your session has expired. Please sign in again.", (int)response.StatusCode);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new WebClientException("You do not have permission to perform this action.", (int)response.StatusCode);
        }

        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = ExtractMessage(text) ?? "The API request failed.";
        throw new WebClientException(message, (int)response.StatusCode);
    }

    private string? ExtractMessage(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.TryGetProperty("message", out var message))
            {
                return message.GetString();
            }

            if (doc.RootElement.TryGetProperty("title", out var title))
            {
                return title.GetString();
            }
        }
        catch (JsonException ex)
        {
            _logger.LogDebug(ex, "Could not parse API error payload");
        }

        return text.Length > 300 ? text[..300] : text;
    }

    private Task AddAuthorizationAsync()
    {
        var token = _httpContextAccessor.HttpContext?.User.FindFirstValue("access_token");
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new WebClientException("You need to sign in first.");
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return Task.CompletedTask;
    }

    private static string BuildQuery(Dictionary<string, string?> values)
    {
        var parts = values
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}");

        var query = string.Join('&', parts);
        return string.IsNullOrWhiteSpace(query) ? string.Empty : "?" + query;
    }
}
