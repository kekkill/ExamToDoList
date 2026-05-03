using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Dtos.Employees;
using Moq;
using Xunit;

namespace Tests;

public class EmployeeServiceTests
{
    [Fact]
    public async Task CreateAsync_SavesEmployee()
    {
        var employees = new Mock<IEmployeeRepository>();
        Employee? addedEmployee = null;

        employees.Setup(x => x.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(employee =>
            {
                employee.Id = 3;
                addedEmployee = employee;
            })
            .Returns(Task.CompletedTask);

        employees.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var service = new EmployeeService(employees.Object);

        var result = await service.CreateAsync(new CreateEmployeeDto
        {
            Name = " Alice ",
            Age = 25,
            Speciality = " Developer ",
            EmploymentDate = new DateTime(2024, 2, 1)
        });

        Assert.Equal(3, result.Id);
        Assert.Equal("Alice", result.Name);
        Assert.Equal("Developer", result.Speciality);

        Assert.NotNull(addedEmployee);
        Assert.Equal("Alice", addedEmployee!.Name);
        Assert.Equal("Developer", addedEmployee.Speciality);
    }

    [Fact]
    public async Task UploadAvatarAsync_SavesAvatar()
    {
        var employees = new Mock<IEmployeeRepository>();
        var employee = new Employee { Id = 5, Name = "Alice" };
        var avatar = new byte[] { 1, 2, 3 };

        employees.Setup(x => x.GetTrackedByIdAsync(5))
            .ReturnsAsync(employee);

        employees.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var service = new EmployeeService(employees.Object);

        await service.UploadAvatarAsync(5, avatar, "avatar.png", "image/png");

        Assert.Same(avatar, employee.AvatarBytes);
        Assert.Equal("avatar.png", employee.AvatarFileName);
        Assert.Equal("image/png", employee.AvatarContentType);
    }
}
