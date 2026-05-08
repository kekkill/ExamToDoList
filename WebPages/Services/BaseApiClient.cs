using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public abstract class BaseApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ISessionService? _sessionService;
    private readonly ILogger _logger;

    protected BaseApiClient(
        HttpClient httpClient,
        ILogger logger,
        ISessionService? sessionService = null)
    {
        _httpClient = httpClient;
        _logger = logger;
        _sessionService = sessionService;
    }

    protected async Task<T> GetAsync<T>(string uri)
    {
        using var request = CreateRequest(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        return await ReadResponseAsync<T>(response);
    }

    protected async Task<TResponse> PostAsync<TRequest, TResponse>(string uri, TRequest body)
    {
        using var request = CreateRequest(HttpMethod.Post, uri, CreateJsonContent(body));
        using var response = await _httpClient.SendAsync(request);
        return await ReadResponseAsync<TResponse>(response);
    }

    protected async Task<TResponse> PutAsync<TRequest, TResponse>(string uri, TRequest body)
    {
        using var request = CreateRequest(HttpMethod.Put, uri, CreateJsonContent(body));
        using var response = await _httpClient.SendAsync(request);
        return await ReadResponseAsync<TResponse>(response);
    }

    protected async Task DeleteAsync(string uri)
    {
        using var request = CreateRequest(HttpMethod.Delete, uri);
        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowWebClientExceptionAsync(response);
        }
    }

    protected async Task PostMultipartAsync(string uri, MultipartFormDataContent content)
    {
        using var request = CreateRequest(HttpMethod.Post, uri, content);
        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowWebClientExceptionAsync(response);
        }
    }

    protected async Task<(byte[]? Content, string ContentType)> GetBytesOrNullAsync(string uri)
    {
        using var request = CreateRequest(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return (null, "application/octet-stream");
        }

        if (!response.IsSuccessStatusCode)
        {
            await ThrowWebClientExceptionAsync(response);
        }

        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        var content = await response.Content.ReadAsByteArrayAsync();
        return (content, contentType);
    }

    protected string BuildAbsoluteUrl(string relativeOrAbsoluteUrl)
    {
        if (Uri.TryCreate(relativeOrAbsoluteUrl, UriKind.Absolute, out var absoluteUri))
        {
            return absoluteUri.ToString();
        }

        return new Uri(_httpClient.BaseAddress!, relativeOrAbsoluteUrl).ToString();
    }

    protected static string BuildQueryString(IEnumerable<KeyValuePair<string, string?>> values)
    {
        return string.Join(
            "&",
            values
                .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}"));
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string uri, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, uri);

        if (_sessionService?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(_sessionService.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessionService.AccessToken);
        }

        if (content is not null)
        {
            request.Content = content;
        }

        return request;
    }

    private static StringContent CreateJsonContent<TRequest>(TRequest body)
    {
        var json = JsonSerializer.Serialize(body, JsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private async Task<T> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            await ThrowWebClientExceptionAsync(response);
        }

        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new WebClientException("The API returned an empty response.");
        }

        var result = JsonSerializer.Deserialize<T>(content, JsonOptions);
        return result ?? throw new WebClientException("The API returned invalid data.");
    }

    private async Task ThrowWebClientExceptionAsync(HttpResponseMessage response)
    {
        var message = await ReadErrorMessageAsync(response);
        throw new WebClientException(message, (int)response.StatusCode);
    }

    private async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        string? content;
        try
        {
            content = await response.Content.ReadAsStringAsync();
        }
        catch (Exception exception)
        {
            _logger.LogDebug(exception, "Could not read API error response");
            content = null;
        }

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                var apiError = JsonSerializer.Deserialize<ApiErrorResponse>(content, JsonOptions);
                if (apiError is not null)
                {
                    var details = apiError.Details.Count > 0
                        ? Environment.NewLine + string.Join(Environment.NewLine, apiError.Details)
                        : string.Empty;

                    if (!string.IsNullOrWhiteSpace(apiError.Message))
                    {
                        return apiError.Message + details;
                    }
                }

                using var document = JsonDocument.Parse(content);
                if (document.RootElement.TryGetProperty("message", out var messageElement))
                {
                    var message = messageElement.GetString();
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return message;
                    }
                }

                if (document.RootElement.TryGetProperty("title", out var titleElement))
                {
                    var title = titleElement.GetString();
                    if (!string.IsNullOrWhiteSpace(title))
                    {
                        return title;
                    }
                }
            }
            catch (JsonException exception)
            {
                _logger.LogDebug(exception, "Could not parse API error response");
            }

            return content.Length > 500 ? content[..500] : content;
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Authorization failed. Please log in again.",
            HttpStatusCode.Forbidden => "You do not have permission to perform this action.",
            HttpStatusCode.NotFound => "Requested item was not found.",
            _ => $"Server returned status code {(int)response.StatusCode}."
        };
    }
}
