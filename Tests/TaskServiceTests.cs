using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tests;

public sealed class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepository = new(MockBehavior.Strict);
    private readonly Mock<IEmployeeRepository> _employeeRepository = new(MockBehavior.Strict);

    [Fact]
    public async Task SearchAsync_ShouldNormalizePagingAndMapEmployeeName()
    {
        var task = new EmployeeTask
        {
            Id = 7,
            Title = "Prepare report",
            Description = "Monthly report",
            DueDate = new DateTime(2024, 3, 1),
            Status = 1,
            Priority = 2,
            EmployeeId = 4,
            Employee = new Employee { Id = 4, Name = "Alice" }
        };
        IReadOnlyCollection<EmployeeTask> tasks = new[] { task };
        TaskSearchDto? capturedRequest = null;

        _taskRepository
            .Setup(x => x.SearchAsync(It.IsAny<TaskSearchDto>()))
            .Callback<TaskSearchDto>(request => capturedRequest = request)
            .ReturnsAsync((tasks, 1));

        var sut = CreateSut();

        var result = await sut.SearchAsync(new TaskSearchDto
        {
            Search = "report",
            Page = 0,
            PageSize = 500
        });

        Assert.NotNull(capturedRequest);
        Assert.Equal(1, capturedRequest!.Page);
        Assert.Equal(100, capturedRequest.PageSize);
        Assert.Equal(1, result.Page);
        Assert.Equal(100, result.PageSize);
        Assert.Equal(1, result.TotalCount);

        var item = Assert.Single(result.Items);
        Assert.Equal(7, item.Id);
        Assert.Equal("Prepare report", item.Title);
        Assert.Equal("Alice", item.EmployeeName);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMappedTaskDetails()
    {
        var task = new EmployeeTask
        {
            Id = 8,
            Title = "Fix bug",
            Description = "Critical bug",
            DueDate = new DateTime(2024, 5, 1),
            Status = 2,
            Priority = 1,
            EmployeeId = 3,
            Employee = new Employee { Id = 3, Name = "Bob" }
        };

        _taskRepository
            .Setup(x => x.GetByIdAsync(8))
            .ReturnsAsync(task);

        var sut = CreateSut();

        var result = await sut.GetByIdAsync(8);

        Assert.Equal(8, result.Id);
        Assert.Equal("Fix bug", result.Title);
        Assert.Equal("Critical bug", result.Description);
        Assert.Equal(new DateTime(2024, 5, 1), result.DueDate);
        Assert.Equal(2, result.Status);
        Assert.Equal(1, result.Priority);
        Assert.Equal(3, result.EmployeeId);
        Assert.Equal("Bob", result.EmployeeName);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        _taskRepository
            .Setup(x => x.GetByIdAsync(404))
            .ReturnsAsync((EmployeeTask?)null);

        var sut = CreateSut();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => sut.GetByIdAsync(404));

        Assert.Equal("Task was not found.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_ShouldTrimValuesPersistTaskAndReturnEmployeeName()
    {
        var employee = new Employee { Id = 5, Name = "Charlie" };
        EmployeeTask? capturedTask = null;

        _employeeRepository
            .Setup(x => x.GetByIdAsync(5))
            .ReturnsAsync(employee);
        _taskRepository
            .Setup(x => x.AddAsync(It.IsAny<EmployeeTask>()))
            .Callback<EmployeeTask>(task =>
            {
                task.Id = 12;
                capturedTask = task;
            })
            .Returns(Task.CompletedTask);
        _taskRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var result = await sut.CreateAsync(new CreateTaskDto
        {
            Title = " Prepare report ",
            Description = " Monthly report ",
            DueDate = new DateTime(2024, 7, 10, 18, 0, 0),
            Status = 2,
            Priority = 1,
            EmployeeId = 5
        });

        Assert.NotNull(capturedTask);
        Assert.Equal(12, capturedTask!.Id);
        Assert.Equal("Prepare report", capturedTask.Title);
        Assert.Equal("Monthly report", capturedTask.Description);
        Assert.Equal(new DateTime(2024, 7, 10), capturedTask.DueDate);
        Assert.Equal(2, capturedTask.Status);
        Assert.Equal(1, capturedTask.Priority);
        Assert.Equal(5, capturedTask.EmployeeId);

        Assert.Equal(12, result.Id);
        Assert.Equal("Prepare report", result.Title);
        Assert.Equal("Charlie", result.EmployeeName);
        _taskRepository.Verify(x => x.AddAsync(It.IsAny<EmployeeTask>()), Times.Once);
        _taskRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenTitleAndDueDateAreInvalid()
    {
        var sut = CreateSut();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => sut.CreateAsync(new CreateTaskDto
        {
            Title = " ",
            DueDate = new DateTime(1999, 12, 31),
            EmployeeId = 1
        }));

        Assert.Equal("Task validation failed.", exception.Message);
        Assert.Contains(exception.Details, detail => detail.Contains("Task title is required."));
        Assert.Contains(exception.Details, detail => detail.Contains("Task due date is invalid."));
        _employeeRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
        _taskRepository.Verify(x => x.AddAsync(It.IsAny<EmployeeTask>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFoundException_WhenEmployeeDoesNotExist()
    {
        _employeeRepository
            .Setup(x => x.GetByIdAsync(404))
            .ReturnsAsync((Employee?)null);

        var sut = CreateSut();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => sut.CreateAsync(new CreateTaskDto
        {
            Title = "Prepare report",
            EmployeeId = 404
        }));

        Assert.Equal("Employee for task was not found.", exception.Message);
        _taskRepository.Verify(x => x.AddAsync(It.IsAny<EmployeeTask>()), Times.Never);
        _taskRepository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateTrackedTaskAndReturnFreshDetails()
    {
        var employee = new Employee { Id = 9, Name = "Updated employee" };
        var trackedTask = new EmployeeTask
        {
            Id = 20,
            Title = "Old title",
            Description = "Old description",
            DueDate = new DateTime(2024, 1, 1),
            Status = 1,
            Priority = 2,
            EmployeeId = 3,
            CreatedAtUtc = new DateTime(2024, 1, 1)
        };

        _taskRepository
            .Setup(x => x.GetTrackedByIdAsync(20))
            .ReturnsAsync(trackedTask);
        _employeeRepository
            .Setup(x => x.GetByIdAsync(9))
            .ReturnsAsync(employee);
        _taskRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);
        _taskRepository
            .Setup(x => x.GetByIdAsync(20))
            .ReturnsAsync(() => new EmployeeTask
            {
                Id = trackedTask.Id,
                Title = trackedTask.Title,
                Description = trackedTask.Description,
                DueDate = trackedTask.DueDate,
                Status = trackedTask.Status,
                Priority = trackedTask.Priority,
                EmployeeId = trackedTask.EmployeeId,
                Employee = employee,
                CreatedAtUtc = trackedTask.CreatedAtUtc,
                UpdatedAtUtc = trackedTask.UpdatedAtUtc
            });

        var sut = CreateSut();

        var result = await sut.UpdateAsync(20, new UpdateTaskDto
        {
            Title = " New title ",
            Description = " New description ",
            DueDate = new DateTime(2024, 8, 15, 12, 0, 0),
            Status = 3,
            Priority = 1,
            EmployeeId = 9
        });

        Assert.Equal("New title", trackedTask.Title);
        Assert.Equal("New description", trackedTask.Description);
        Assert.Equal(new DateTime(2024, 8, 15), trackedTask.DueDate);
        Assert.Equal(3, trackedTask.Status);
        Assert.Equal(1, trackedTask.Priority);
        Assert.Equal(9, trackedTask.EmployeeId);
        Assert.Equal("New title", result.Title);
        Assert.Equal("Updated employee", result.EmployeeName);
        _taskRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        _taskRepository
            .Setup(x => x.GetTrackedByIdAsync(404))
            .ReturnsAsync((EmployeeTask?)null);

        var sut = CreateSut();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => sut.UpdateAsync(404, new UpdateTaskDto
        {
            Title = "Title",
            EmployeeId = 1
        }));

        Assert.Equal("Task was not found.", exception.Message);
        _employeeRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveExistingTaskAndSaveChanges()
    {
        var task = new EmployeeTask { Id = 30, Title = "Delete me" };

        _taskRepository
            .Setup(x => x.GetTrackedByIdAsync(30))
            .ReturnsAsync(task);
        _taskRepository
            .Setup(x => x.Remove(task));
        _taskRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        await sut.DeleteAsync(30);

        _taskRepository.Verify(x => x.Remove(task), Times.Once);
        _taskRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        _taskRepository
            .Setup(x => x.GetTrackedByIdAsync(404))
            .ReturnsAsync((EmployeeTask?)null);

        var sut = CreateSut();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => sut.DeleteAsync(404));

        Assert.Equal("Task was not found.", exception.Message);
        _taskRepository.Verify(x => x.Remove(It.IsAny<EmployeeTask>()), Times.Never);
        _taskRepository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    private TaskService CreateSut()
    {
        return new TaskService(
            _taskRepository.Object,
            _employeeRepository.Object,
            NullLogger<TaskService>.Instance);
    }
}
