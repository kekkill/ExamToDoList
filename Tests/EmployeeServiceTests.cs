using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos.Employees;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tests;

public sealed class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepository = new(MockBehavior.Strict);

    private EmployeeService CreateSut()
    {
        return new EmployeeService(
            _employeeRepository.Object,
            NullLogger<EmployeeService>.Instance);
    }

    [Fact]
    public async Task SearchAsync_NormalizesPagingAndMapsAvatarUrl()
    {
        EmployeeSearchDto? capturedRequest = null;
        IReadOnlyCollection<Employee> employees = new[]
        {
            new Employee
            {
                Id = 7,
                Name = "John Doe",
                Age = 28,
                Speciality = "QA Engineer",
                EmploymentDate = new DateTime(2024, 1, 15),
                AvatarBytes = new byte[] { 1, 2, 3 },
                AvatarContentType = "image/png"
            }
        };

        _employeeRepository
            .Setup(repository => repository.SearchAsync(It.IsAny<EmployeeSearchDto>()))
            .Callback<EmployeeSearchDto>(request => capturedRequest = request)
            .ReturnsAsync((employees, 25));

        var request = new EmployeeSearchDto
        {
            Search = "john",
            Page = -5,
            PageSize = 500
        };

        var result = await CreateSut().SearchAsync(request);

        Assert.NotNull(capturedRequest);
        Assert.Equal(1, capturedRequest!.Page);
        Assert.Equal(100, capturedRequest.PageSize);
        Assert.Equal(1, result.Page);
        Assert.Equal(100, result.PageSize);
        Assert.Equal(25, result.TotalCount);

        var item = Assert.Single(result.Items);
        Assert.True(item.HasAvatar);
        Assert.Equal("/api/employees/7/avatar", item.AvatarUrl);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_TrimsAndPersistsEmployee()
    {
        Employee? createdEmployee = null;

        _employeeRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(employee =>
            {
                employee.Id = 5;
                createdEmployee = employee;
            })
            .Returns(Task.CompletedTask);

        _employeeRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var request = new CreateEmployeeDto
        {
            Name = "  John Doe  ",
            Age = 28,
            Speciality = "  QA Engineer  ",
            EmploymentDate = new DateTime(2024, 1, 15, 10, 30, 0)
        };

        var result = await CreateSut().CreateAsync(request);

        Assert.NotNull(createdEmployee);
        Assert.Equal(5, createdEmployee!.Id);
        Assert.Equal("John Doe", createdEmployee.Name);
        Assert.Equal(28, createdEmployee.Age);
        Assert.Equal("QA Engineer", createdEmployee.Speciality);
        Assert.Equal(new DateTime(2024, 1, 15), createdEmployee.EmploymentDate);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal("QA Engineer", result.Speciality);
        _employeeRepository.Verify(repository => repository.AddAsync(It.IsAny<Employee>()), Times.Once);
        _employeeRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationExceptionAndDoesNotPersist()
    {
        var request = new CreateEmployeeDto
        {
            Name = " ",
            Age = 17,
            Speciality = " ",
            EmploymentDate = DateTime.UtcNow.Date.AddDays(1)
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => CreateSut().CreateAsync(request));

        Assert.Equal("Employee validation failed.", exception.Message);
        Assert.Contains("Employee name is required.", exception.Details);
        Assert.Contains("Employee age must be between 18 and 100.", exception.Details);
        Assert.Contains("Employee speciality is required.", exception.Details);
        Assert.Contains("Employment date cannot be in the future.", exception.Details);
        _employeeRepository.Verify(repository => repository.AddAsync(It.IsAny<Employee>()), Times.Never);
        _employeeRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UploadAvatarAsync_NonImageContentType_ThrowsValidationExceptionAndDoesNotQueryDatabase()
    {
        var exception = await Assert.ThrowsAsync<ValidationException>(() => CreateSut().UploadAvatarAsync(
            id: 1,
            content: new byte[] { 1, 2, 3 },
            fileName: "avatar.txt",
            contentType: "text/plain"));

        Assert.Equal("Only image files are allowed.", exception.Message);
        Assert.Empty(exception.Details);
        _employeeRepository.Verify(repository => repository.GetTrackedByIdAsync(It.IsAny<int>()), Times.Never);
        _employeeRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UploadAvatarAsync_ValidImage_UpdatesEmployeeAvatar()
    {
        var employee = new Employee { Id = 5, Name = "John" };
        var avatarContent = new byte[] { 9, 8, 7 };

        _employeeRepository
            .Setup(repository => repository.GetTrackedByIdAsync(5))
            .ReturnsAsync(employee);

        _employeeRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        await CreateSut().UploadAvatarAsync(5, avatarContent, "avatar.png", "image/png");

        Assert.Same(avatarContent, employee.AvatarBytes);
        Assert.Equal("avatar.png", employee.AvatarFileName);
        Assert.Equal("image/png", employee.AvatarContentType);
        _employeeRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAvatarAsync_ExistingAvatar_ReturnsContentAndContentType()
    {
        var avatarContent = new byte[] { 1, 2, 3 };
        var employee = new Employee
        {
            Id = 5,
            AvatarBytes = avatarContent,
            AvatarContentType = "image/png"
        };

        _employeeRepository
            .Setup(repository => repository.GetByIdAsync(5))
            .ReturnsAsync(employee);

        var result = await CreateSut().GetAvatarAsync(5);

        Assert.Same(avatarContent, result.Content);
        Assert.Equal("image/png", result.ContentType);
    }
}
