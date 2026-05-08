using Api.Dtos.Common;
using Api.Dtos.Tasks;

namespace Api.Application.Interfaces;

public interface ITaskService
{
    Task<PagedResultDto<TaskListItemDto>> SearchAsync(TaskSearchDto request);

    Task<TaskDetailsDto> GetByIdAsync(int id);

    Task<TaskDetailsDto> CreateAsync(CreateTaskDto request);

    Task<TaskDetailsDto> UpdateAsync(int id, UpdateTaskDto request);

    Task DeleteAsync(int id);
}
