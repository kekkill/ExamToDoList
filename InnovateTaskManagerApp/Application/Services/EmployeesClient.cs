using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using Client.Application.Interfaces;
using Client.Application.Models;

namespace Client.Application.Services;

public sealed class EmployeesClient : BaseApiClient, IEmployeesClient
{
    public EmployeesClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
    }

    public async Task<PagedResultModel<EmployeeListItemModel>> SearchAsync(EmployeeSearchModel request)
    {
        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        var result = await GetAsync<PagedResultModel<EmployeeListItemModel>>($"api/employees?{query}");

        foreach (var item in result.Items)
        {
            if (!string.IsNullOrWhiteSpace(item.AvatarUrl))
            {
                item.AvatarUrl = BuildAbsoluteUrl(item.AvatarUrl);
            }

            if (item.HasAvatar)
            {
                item.AvatarBytes = await GetAvatarAsync(item.Id);
            }
        }

        return result;
    }

    public async Task<IReadOnlyCollection<EmployeeLookupModel>> GetLookupAsync()
    {
        var result = await SearchAsync(new EmployeeSearchModel
        {
            Page = 1,
            PageSize = 100
        });

        return result.Items
            .OrderBy(x => x.Name)
            .Select(x => new EmployeeLookupModel
            {
                Id = x.Id,
                Name = x.Name,
                AvatarUrl = x.AvatarUrl,
                AvatarBytes = x.AvatarBytes
            })
            .ToArray();
    }

    public async Task<EmployeeDetailsModel> GetByIdAsync(int id)
    {
        var employee = await GetAsync<EmployeeDetailsModel>($"api/employees/{id}");

        if (!string.IsNullOrWhiteSpace(employee.AvatarUrl))
        {
            employee.AvatarUrl = BuildAbsoluteUrl(employee.AvatarUrl);
        }

        if (employee.HasAvatar)
        {
            employee.AvatarBytes = await GetAvatarAsync(employee.Id);
        }

        return employee;
    }

    public Task<EmployeeDetailsModel> CreateAsync(SaveEmployeeModel request)
    {
        return PostAsync<SaveEmployeeModel, EmployeeDetailsModel>("api/employees", request);
    }

    public Task<EmployeeDetailsModel> UpdateAsync(int id, SaveEmployeeModel request)
    {
        return PutAsync<SaveEmployeeModel, EmployeeDetailsModel>($"api/employees/{id}", request);
    }

    public Task DeleteAsync(int id)
    {
        return DeleteAsync($"api/employees/{id}");
    }

    public async Task UploadAvatarAsync(int id, string filePath)
    {
        await using var fileStream = File.OpenRead(filePath);
        using var fileContent = new StreamContent(fileStream);

        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(GetImageContentType(filePath));

        using var content = new MultipartFormDataContent();
        content.Add(fileContent, "file", Path.GetFileName(filePath));

        await PostMultipartAsync($"api/employees/{id}/avatar", content);
    }

    public Task<byte[]?> GetAvatarAsync(int id)
    {
        return GetBytesOrNullAsync($"api/employees/{id}/avatar");
    }

    private static string GetImageContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".bmp" => "image/bmp",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };
    }
}