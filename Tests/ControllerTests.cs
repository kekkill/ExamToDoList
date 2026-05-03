using System.Security.Claims;
using Api.Application.Interfaces;
using Api.Controllers;
using Api.Dtos.Common;
using Api.Dtos.Employees;
using Api.Dtos.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Tests;

public sealed class ControllerTests
{
    [Fact]
    public async Task EmployeesController_UploadAvatar_ShouldReturnBadRequest_WhenFileIsMissing()
    {
        var employeeService = new Mock<IEmployeeService>(MockBehavior.Strict);
        var controller = new EmployeesController(employeeService.Object);

        var result = await controller.UploadAvatar(7, null!);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Avatar file is required.", badRequest.Value);
        employeeService.Verify(x => x.UploadAvatarAsync(
            It.IsAny<int>(),
            It.IsAny<byte[]>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EmployeesController_UploadAvatar_ShouldForwardFileContentToService_WhenFileIsProvided()
    {
        var employeeService = new Mock<IEmployeeService>(MockBehavior.Strict);
        var bytes = new byte[] { 1, 2, 3, 4 };
        await using var stream = new MemoryStream(bytes);
        var file = new FormFile(stream, 0, bytes.Length, "file", "avatar.png")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png"
        };

        employeeService
            .Setup(x => x.UploadAvatarAsync(
                7,
                It.Is<byte[]>(content => content.SequenceEqual(bytes)),
                "avatar.png",
                "image/png"))
            .Returns(Task.CompletedTask);

        var controller = new EmployeesController(employeeService.Object);

        var result = await controller.UploadAvatar(7, file);

        Assert.IsType<NoContentResult>(result);
        employeeService.Verify(x => x.UploadAvatarAsync(
            7,
            It.Is<byte[]>(content => content.SequenceEqual(bytes)),
            "avatar.png",
            "image/png"), Times.Once);
    }

    [Fact]
    public async Task TasksController_Search_ShouldOverrideEmployeeIdWithCurrentWorkerClaim_WhenUserIsWorker()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        var response = new PagedResultDto<TaskListItemDto>
        {
            Items = Array.Empty<TaskListItemDto>(),
            Page = 2,
            PageSize = 20,
            TotalCount = 0
        };
        TaskSearchDto? capturedRequest = null;

        taskService
            .Setup(x => x.SearchAsync(It.IsAny<TaskSearchDto>()))
            .Callback<TaskSearchDto>(request => capturedRequest = request)
            .ReturnsAsync(response);

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Worker", employeeId: 42)
        };

        var result = await controller.Search(employeeId: 999, page: 2, pageSize: 20);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(response, ok.Value);
        Assert.NotNull(capturedRequest);
        Assert.Equal(42, capturedRequest!.EmployeeId);
        Assert.Equal(2, capturedRequest.Page);
        Assert.Equal(20, capturedRequest.PageSize);
    }

    [Fact]
    public async Task TasksController_Search_ShouldKeepRequestedEmployeeId_WhenUserIsAdmin()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        var response = new PagedResultDto<TaskListItemDto>
        {
            Items = Array.Empty<TaskListItemDto>(),
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        };
        TaskSearchDto? capturedRequest = null;

        taskService
            .Setup(x => x.SearchAsync(It.IsAny<TaskSearchDto>()))
            .Callback<TaskSearchDto>(request => capturedRequest = request)
            .ReturnsAsync(response);

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Admin")
        };

        var result = await controller.Search(employeeId: 999);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(response, ok.Value);
        Assert.NotNull(capturedRequest);
        Assert.Equal(999, capturedRequest!.EmployeeId);
    }

    [Fact]
    public async Task TasksController_GetById_ShouldReturnForbid_WhenWorkerRequestsAnotherEmployeeTask()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        taskService
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(new TaskDetailsDto
            {
                Id = 10,
                Title = "Private task",
                EmployeeId = 99
            });

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Worker", employeeId: 42)
        };

        var result = await controller.GetById(10);

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task TasksController_GetById_ShouldReturnOk_WhenWorkerRequestsOwnTask()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        var task = new TaskDetailsDto
        {
            Id = 10,
            Title = "Own task",
            EmployeeId = 42
        };
        taskService
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(task);

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Worker", employeeId: 42)
        };

        var result = await controller.GetById(10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(task, ok.Value);
    }

    [Fact]
    public async Task TasksController_Update_ShouldReturnForbidAndNotUpdate_WhenWorkerTriesToUpdateAnotherEmployeeTask()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        taskService
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(new TaskDetailsDto
            {
                Id = 10,
                Title = "Other employee task",
                EmployeeId = 99
            });

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Worker", employeeId: 42)
        };

        var result = await controller.Update(10, new UpdateTaskDto
        {
            Title = "Updated",
            EmployeeId = 99,
            Status = 2,
            Priority = 3
        });

        Assert.IsType<ForbidResult>(result.Result);
        taskService.Verify(x => x.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateTaskDto>()), Times.Never);
    }

    [Fact]
    public async Task TasksController_Update_ShouldForceWorkerEmployeeId_WhenWorkerUpdatesOwnTask()
    {
        var taskService = new Mock<ITaskService>(MockBehavior.Strict);
        UpdateTaskDto? capturedRequest = null;
        var updatedTask = new TaskDetailsDto
        {
            Id = 10,
            Title = "Updated",
            EmployeeId = 42
        };

        taskService
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(new TaskDetailsDto
            {
                Id = 10,
                Title = "Own task",
                EmployeeId = 42
            });
        taskService
            .Setup(x => x.UpdateAsync(10, It.IsAny<UpdateTaskDto>()))
            .Callback<int, UpdateTaskDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(updatedTask);

        var controller = new TasksController(taskService.Object)
        {
            ControllerContext = CreateControllerContext("Worker", employeeId: 42)
        };

        var result = await controller.Update(10, new UpdateTaskDto
        {
            Title = "Updated",
            EmployeeId = 999,
            Status = 2,
            Priority = 3
        });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updatedTask, ok.Value);
        Assert.NotNull(capturedRequest);
        Assert.Equal(42, capturedRequest!.EmployeeId);
    }

    private static ControllerContext CreateControllerContext(string role, int? employeeId = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Role, role)
        };

        if (employeeId.HasValue)
        {
            claims.Add(new Claim("employee_id", employeeId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "TestAuth");
        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }
}
