using Client.Application.Models;

namespace Client.Application.Interfaces;

public interface ITasksClient
{
    Task<PagedResultModel<TaskListItemModel>> SearchAsync(TaskSearchModel request);

    Task<TaskDetailsModel> GetByIdAsync(int id);

    Task<TaskDetailsModel> CreateAsync(SaveTaskModel request);

    Task<TaskDetailsModel> UpdateAsync(int id, SaveTaskModel request);

    Task DeleteAsync(int id);
}
