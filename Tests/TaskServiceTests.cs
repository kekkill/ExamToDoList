using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Dtos.Tasks;
using Moq;
using Xunit;

namespace Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_SavesTaskForEmployee()
    {
        var tasks = new Mock<ITaskRepository>();
        var employees = new Mock<IEmployeeRepository>();
        var employee = new Employee { Id = 4, Name = "Alice" };
        EmployeeTask? addedTask = null;

        employees.Setup(x => x.GetByIdAsync(4))
            .ReturnsAsync(employee);

        tasks.Setup(x => x.AddAsync(It.IsAny<EmployeeTask>()))
            .Callback<EmployeeTask>(task =>
            {
                task.Id = 9;
                addedTask = task;
            })
            .Returns(Task.CompletedTask);

        tasks.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var service = new TaskService(tasks.Object, employees.Object);

        var result = await service.CreateAsync(new CreateTaskDto
        {
            Title = " Fix bug ",
            Description = " Important ",
            DueDate = new DateTime(2024, 3, 15, 10, 0, 0),
            Status = 1,
            Priority = 2,
            EmployeeId = 4
        });

        Assert.Equal(9, result.Id);
        Assert.Equal("Fix bug", result.Title);
        Assert.Equal("Important", result.Description);
        Assert.Equal("Alice", result.EmployeeName);

        Assert.NotNull(addedTask);
        Assert.Equal("Fix bug", addedTask!.Title);
        Assert.Equal(4, addedTask.EmployeeId);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsTask()
    {
        var tasks = new Mock<ITaskRepository>();
        var employees = new Mock<IEmployeeRepository>();

        tasks.Setup(x => x.GetByIdAsync(7))
            .ReturnsAsync(new EmployeeTask
            {
                Id = 7,
                Title = "Task 1",
                Status = 1,
                Priority = 2,
                EmployeeId = 4,
                Employee = new Employee { Id = 4, Name = "Alice" }
            });

        var service = new TaskService(tasks.Object, employees.Object);

        var result = await service.GetByIdAsync(7);

        Assert.Equal(7, result.Id);
        Assert.Equal("Task 1", result.Title);
        Assert.Equal("Alice", result.EmployeeName);
    }
}
