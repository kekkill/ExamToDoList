using Auth.Application.Interfaces;
using Auth.Application.Security;
using Auth.Application.Services;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Auth.Dtos.Auth;
using Auth.Dtos.Employees;
using Moq;

namespace Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesWorkerAndEmployee()
    {
        var users = new Mock<IUserRepository>();
        var employeeClient = new Mock<IEmployeeClient>();
        var passwords = new Mock<IPasswordService>();
        var jwt = new Mock<IJwtTokenService>();

        UserAccount? addedUser = null;
        CreateEmployeeForRegistrationRequestDto? employeeRequest = null;

        users.Setup(x => x.GetByEmailAsync("john@example.com"))
            .ReturnsAsync((UserAccount?)null);

        passwords.Setup(x => x.HashPassword("secret1"))
            .Returns("hashed-password");

        employeeClient.Setup(x => x.CreateAsync(It.IsAny<CreateEmployeeForRegistrationRequestDto>()))
            .Callback<CreateEmployeeForRegistrationRequestDto>(request =>
            {
                employeeRequest = request;
            })
            .ReturnsAsync(10);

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
            employeeClient.Object,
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

        Assert.NotNull(employeeRequest);
        Assert.Equal("John", employeeRequest!.Name);
        Assert.Equal(25, employeeRequest.Age);
        Assert.Equal("Developer", employeeRequest.Speciality);
        Assert.Equal(new DateTime(2024, 1, 10), employeeRequest.EmploymentDate);

        Assert.NotNull(addedUser);
        Assert.Equal("john@example.com", addedUser!.Email);
        Assert.Equal("hashed-password", addedUser.PasswordHash);
        Assert.Equal(UserRole.Worker, addedUser.Role);
        Assert.Equal(10, addedUser.EmployeeId);
        Assert.True(addedUser.IsActive);
    }

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsAreValid()
    {
        var users = new Mock<IUserRepository>();
        var employeeClient = new Mock<IEmployeeClient>();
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
            employeeClient.Object,
            passwords.Object,
            jwt.Object);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = " worker@example.com ",
            Password = "secret1"
        });

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Equal("worker@example.com", result.Email);
        Assert.Equal(UserRole.Worker.ToString(), result.Role);
        Assert.Equal(11, result.EmployeeId);
        Assert.Equal(expiresAt, result.ExpiresAtUtc);
    }
}