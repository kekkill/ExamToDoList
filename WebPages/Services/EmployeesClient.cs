using System.Net.Http.Headers;
using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public sealed class EmployeesClient : BaseApiClient, IEmployeesClient
{
    public EmployeesClient(
        HttpClient httpClient,
        ISessionService sessionService,
        ILogger<EmployeesClient> logger)
        : base(httpClient, logger, sessionService)
    {
    }

    public async Task<PagedResult<EmployeeDto>> SearchAsync(EmployeeSearchModel request)
    {
        request.Page = request.Page <= 0 ? 1 : request.Page;
        request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["ageFrom"] = request.AgeFrom?.ToString(),
            ["ageTo"] = request.AgeTo?.ToString(),
            ["employmentDateFrom"] = request.EmploymentDateFrom?.ToString("yyyy-MM-dd"),
            ["employmentDateTo"] = request.EmploymentDateTo?.ToString("yyyy-MM-dd"),
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        var result = await GetAsync<PagedResult<EmployeeDto>>(
            string.IsNullOrWhiteSpace(query) ? "api/employees" : $"api/employees?{query}");

        foreach (var item in result.Items)
        {
            if (!string.IsNullOrWhiteSpace(item.AvatarUrl))
            {
                item.AvatarUrl = BuildAbsoluteUrl(item.AvatarUrl);
            }
        }

        return result;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetLookupAsync()
    {
        var result = await SearchAsync(new EmployeeSearchModel
        {
            Page = 1,
            PageSize = 100
        });

        return result.Items
            .OrderBy(x => x.Name)
            .ToArray();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        var employee = await GetAsync<EmployeeDto>($"api/employees/{id}");
        if (!string.IsNullOrWhiteSpace(employee.AvatarUrl))
        {
            employee.AvatarUrl = BuildAbsoluteUrl(employee.AvatarUrl);
        }

        return employee;
    }

    public Task<EmployeeDto> CreateAsync(EmployeeEditModel request)
    {
        return PostAsync<object, EmployeeDto>("api/employees", new
        {
            request.Name,
            request.Age,
            request.Speciality,
            request.EmploymentDate
        });
    }

    public Task<EmployeeDto> UpdateAsync(int id, EmployeeEditModel request)
    {
        return PutAsync<object, EmployeeDto>($"api/employees/{id}", new
        {
            request.Name,
            request.Age,
            request.Speciality,
            request.EmploymentDate
        });
    }

    public Task DeleteAsync(int id)
    {
        return DeleteAsync($"api/employees/{id}");
    }

    public async Task UploadAvatarAsync(int id, IFormFile file)
    {
        byte[] bytes;
        await using (var fileStream = file.OpenReadStream())
        using (var memoryStream = new MemoryStream())
        {
            await fileStream.CopyToAsync(memoryStream);
            bytes = memoryStream.ToArray();
        }

        using var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(GetImageContentType(file.FileName));

        using var content = new MultipartFormDataContent();
        content.Add(fileContent, "file", Path.GetFileName(file.FileName));

        await PostMultipartAsync($"api/employees/{id}/avatar", content);
    }

    public Task<(byte[]? Content, string ContentType)> GetAvatarAsync(int id)
    {
        return GetBytesOrNullAsync($"api/employees/{id}/avatar");
    }

    private static string GetImageContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".bmp" => "image/bmp",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
