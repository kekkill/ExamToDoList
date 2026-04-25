using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos.Common;
using Api.Dtos.Tasks;

namespace Api.Application.Services;

public sealed class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ITaskRepository taskRepository,
        IEmployeeRepository employeeRepository,
        ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<PagedResultDto<TaskListItemDto>> SearchAsync(TaskSearchDto request)
    {
        NormalizeSearch(request);

        var (items, totalCount) = await _taskRepository.SearchAsync(request);

        return new PagedResultDto<TaskListItemDto>
        {
            Items = items.Select(MapListItem).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TaskDetailsDto> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null)
        {
            throw new NotFoundException("Task was not found.");
        }

        return MapDetails(task);
    }

    public async Task<TaskDetailsDto> CreateAsync(CreateTaskDto request)
    {
        ValidateTask(request.Title, request.DueDate);

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);

        if (employee is null)
        {
            throw new NotFoundException("Employee for task was not found.");
        }

        var now = DateTime.UtcNow;

        var task = new EmployeeTask
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            DueDate = request.DueDate?.Date,
            Status = request.Status,
            Priority = request.Priority,
            EmployeeId = request.EmployeeId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Task {TaskTitle} with id {TaskId} was created for employee {EmployeeId}",
            task.Title,
            task.Id,
            task.EmployeeId);

        return new TaskDetailsDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            Priority = task.Priority,
            EmployeeId = employee.Id,
            EmployeeName = employee.Name,
            CreatedAtUtc = task.CreatedAtUtc,
            UpdatedAtUtc = task.UpdatedAtUtc
        };
    }

    public async Task<TaskDetailsDto> UpdateAsync(int id, UpdateTaskDto request)
    {
        ValidateTask(request.Title, request.DueDate);

        var task = await _taskRepository.GetTrackedByIdAsync(id);

        if (task is null)
        {
            throw new NotFoundException("Task was not found.");
        }

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);

        if (employee is null)
        {
            throw new NotFoundException("Employee for task was not found.");
        }

        task.Title = request.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        task.DueDate = request.DueDate?.Date;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.EmployeeId = request.EmployeeId;
        task.UpdatedAtUtc = DateTime.UtcNow;

        await _taskRepository.SaveChangesAsync();

        _logger.LogInformation("Task with id {TaskId} was updated", task.Id);

        var updatedTask = await _taskRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Task was not found.");

        return MapDetails(updatedTask);
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _taskRepository.GetTrackedByIdAsync(id);

        if (task is null)
        {
            throw new NotFoundException("Task was not found.");
        }

        _taskRepository.Remove(task);
        await _taskRepository.SaveChangesAsync();

        _logger.LogInformation("Task with id {TaskId} was deleted", id);
    }

    private static void NormalizeSearch(TaskSearchDto request)
    {
        if (request.Page <= 0)
        {
            request.Page = 1;
        }

        if (request.PageSize <= 0)
        {
            request.PageSize = 10;
        }

        if (request.PageSize > 100)
        {
            request.PageSize = 100;
        }
    }

    private static void ValidateTask(string title, DateTime? dueDate)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors.Add("Task title is required.");
        }

        if (dueDate.HasValue && dueDate.Value.Date < new DateTime(2000, 1, 1))
        {
            errors.Add("Task due date is invalid.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Task validation failed.", errors);
        }
    }

    private static TaskListItemDto MapListItem(EmployeeTask task)
    {
        return new TaskListItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            Priority = task.Priority,
            EmployeeId = task.EmployeeId,
            EmployeeName = task.Employee?.Name ?? string.Empty
        };
    }

    private static TaskDetailsDto MapDetails(EmployeeTask task)
    {
        return new TaskDetailsDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            Priority = task.Priority,
            EmployeeId = task.EmployeeId,
            EmployeeName = task.Employee?.Name ?? string.Empty,
            CreatedAtUtc = task.CreatedAtUtc,
            UpdatedAtUtc = task.UpdatedAtUtc
        };
    }
}
