using Client.Application.Interfaces;
using Client.Application.Models;
using System.Net.Http;

namespace Client.Application.Services;

public sealed class TasksClient : BaseApiClient, ITasksClient
{
    public TasksClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
    }

    public Task<PagedResultModel<TaskListItemModel>> SearchAsync(TaskSearchModel request)
    {
        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["employeeId"] = request.EmployeeId?.ToString(),
            ["status"] = request.Status?.ToString(),
            ["priority"] = request.Priority?.ToString(),
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        return GetAsync<PagedResultModel<TaskListItemModel>>($"api/tasks?{query}");
    }

    public Task<TaskDetailsModel> GetByIdAsync(int id)
    {
        return GetAsync<TaskDetailsModel>($"api/tasks/{id}");
    }

    public Task<TaskDetailsModel> CreateAsync(SaveTaskModel request)
    {
        return PostAsync<SaveTaskModel, TaskDetailsModel>("api/tasks", request);
    }

    public Task<TaskDetailsModel> UpdateAsync(int id, SaveTaskModel request)
    {
        return PutAsync<SaveTaskModel, TaskDetailsModel>($"api/tasks/{id}", request);
    }

    public Task DeleteAsync(int id)
    {
        return DeleteAsync($"api/tasks/{id}");
    }
}
