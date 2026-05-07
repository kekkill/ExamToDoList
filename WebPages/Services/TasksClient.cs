using InnovateTaskManager.WebPages.Models;

namespace InnovateTaskManager.WebPages.Services;

public sealed class TasksClient : BaseApiClient, ITasksClient
{
    public TasksClient(
        HttpClient httpClient,
        ISessionService sessionService,
        ILogger<TasksClient> logger)
        : base(httpClient, logger, sessionService)
    {
    }

    public Task<PagedResult<EmployeeTaskDto>> SearchAsync(TaskSearchModel request)
    {
        request.Page = request.Page <= 0 ? 1 : request.Page;
        request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["employeeId"] = request.EmployeeId?.ToString(),
            ["status"] = request.Status?.ToString(),
            ["priority"] = request.Priority?.ToString(),
            ["dueDateFrom"] = request.DueDateFrom?.ToString("yyyy-MM-dd"),
            ["dueDateTo"] = request.DueDateTo?.ToString("yyyy-MM-dd"),
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        return GetAsync<PagedResult<EmployeeTaskDto>>(
            string.IsNullOrWhiteSpace(query) ? "api/tasks" : $"api/tasks?{query}");
    }

    public Task<EmployeeTaskDto> GetByIdAsync(int id)
    {
        return GetAsync<EmployeeTaskDto>($"api/tasks/{id}");
    }

    public Task<EmployeeTaskDto> CreateAsync(TaskEditModel request)
    {
        return PostAsync<TaskEditModel, EmployeeTaskDto>("api/tasks", request);
    }

    public Task<EmployeeTaskDto> UpdateAsync(int id, TaskEditModel request)
    {
        return PutAsync<TaskEditModel, EmployeeTaskDto>($"api/tasks/{id}", request);
    }

    public Task DeleteAsync(int id)
    {
        return DeleteAsync($"api/tasks/{id}");
    }
}
