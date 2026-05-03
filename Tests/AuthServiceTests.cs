using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Dtos.Auth;
using Moq;
using Xunit;

namespace Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesWorkerAndEmployee()
    {
        var users = new Mock<IUserRepository>();
        var employees = new Mock<IEmployeeRepository>();
        var passwords = new Mock<IPasswordService>();
        var jwt = new Mock<IJwtTokenService>();

        UserAccount? addedUser = null;
        Employee? addedEmployee = null;

        users.Setup(x => x.GetByEmailAsync("john@example.com"))
            .ReturnsAsync((UserAccount?)null);

        passwords.Setup(x => x.HashPassword("secret1"))
            .Returns("hashed-password");

        employees.Setup(x => x.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(employee =>
            {
                employee.Id = 10;
                addedEmployee = employee;
            })
            .Returns(Task.CompletedTask);

        users.Setup(x => x.AddAsync(It.IsAny<UserAccount>()))
            .Callback<UserAccount>(user =>
            {
                user.Id = 5;
                addedUser = user;
            })
            .Returns(Task.CompletedTask);

        users.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var service = new AuthService(
            users.Object,
            employees.Object,
            passwords.Object,
            jwt.Object);

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Email = " JOHN@EXAMPLE.COM ",
            Password = "secret1",
            ConfirmPassword = "secret1",
            Name = " John ",
            Age = 25,
            Speciality = " Developer ",
            EmploymentDate = new DateTime(2024, 1, 10)
        });

        Assert.Equal(5, result.Id);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal(UserRole.Worker.ToString(), result.Role);
        Assert.Equal(10, result.EmployeeId);

        Assert.NotNull(addedEmployee);
        Assert.Equal("John", addedEmployee!.Name);
        Assert.Equal("Developer", addedEmployee.Speciality);

        Assert.NotNull(addedUser);
        Assert.Equal("hashed-password", addedUser!.PasswordHash);
        Assert.Same(addedEmployee, addedUser.Employee);
    }

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsAreValid()
    {
        var users = new Mock<IUserRepository>();
        var employees = new Mock<IEmployeeRepository>();
        var passwords = new Mock<IPasswordService>();
        var jwt = new Mock<IJwtTokenService>();

        var user = new UserAccount
        {
            Id = 7,
            Email = "worker@example.com",
            PasswordHash = "hash",
            Role = UserRole.Worker,
            EmployeeId = 11,
            IsActive = true
        };

        var expiresAt = DateTime.UtcNow.AddMinutes(30);

        users.Setup(x => x.GetByEmailAsync("worker@example.com"))
            .ReturnsAsync(user);

        passwords.Setup(x => x.VerifyPassword("secret1", "hash"))
            .Returns(true);

        jwt.Setup(x => x.CreateToken(user))
            .Returns(new JwtTokenResult
            {
                AccessToken = "jwt-token",
                ExpiresAtUtc = expiresAt
            });

        var service = new AuthService(
            users.Object,
            employees.Object,
            passwords.Object,
            jwt.Object);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = " worker@example.com ",
            Password = "secret1"
        });

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Equal("worker@example.com", result.Email);
        Assert.Equal(11, result.EmployeeId);
    }
}
