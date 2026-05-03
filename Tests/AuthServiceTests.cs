using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos.Auth;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tests;

public sealed class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new(MockBehavior.Strict);
    private readonly Mock<IEmployeeRepository> _employeeRepository = new(MockBehavior.Strict);
    private readonly Mock<IPasswordService> _passwordService = new(MockBehavior.Strict);
    private readonly Mock<IJwtTokenService> _jwtTokenService = new(MockBehavior.Strict);

    private AuthService CreateSut()
    {
        return new AuthService(
            _userRepository.Object,
            _employeeRepository.Object,
            _passwordService.Object,
            _jwtTokenService.Object,
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_CreatesEmployeeAndWorkerUser()
    {
        Employee? createdEmployee = null;
        UserAccount? createdUser = null;

        _userRepository
            .Setup(repository => repository.GetByEmailAsync("john@example.com"))
            .ReturnsAsync((UserAccount?)null);

        _passwordService
            .Setup(service => service.HashPassword("secret1"))
            .Returns("hashed-password");

        _employeeRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(employee =>
            {
                employee.Id = 101;
                createdEmployee = employee;
            })
            .Returns(Task.CompletedTask);

        _userRepository
            .Setup(repository => repository.AddAsync(It.IsAny<UserAccount>()))
            .Callback<UserAccount>(user =>
            {
                user.Id = 202;
                createdUser = user;
            })
            .Returns(Task.CompletedTask);

        _userRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var request = new RegisterRequestDto
        {
            Email = "  JOHN@EXAMPLE.COM  ",
            Password = "secret1",
            ConfirmPassword = "secret1",
            Name = "  John Doe  ",
            Age = 28,
            Speciality = "  QA Engineer  ",
            EmploymentDate = new DateTime(2024, 1, 15)
        };

        var result = await CreateSut().RegisterAsync(request);

        Assert.NotNull(createdEmployee);
        Assert.Equal(101, createdEmployee!.Id);
        Assert.Equal("John Doe", createdEmployee.Name);
        Assert.Equal(28, createdEmployee.Age);
        Assert.Equal("QA Engineer", createdEmployee.Speciality);
        Assert.Equal(new DateTime(2024, 1, 15), createdEmployee.EmploymentDate);

        Assert.NotNull(createdUser);
        Assert.Equal(202, createdUser!.Id);
        Assert.Equal("john@example.com", createdUser.Email);
        Assert.Equal("hashed-password", createdUser.PasswordHash);
        Assert.Equal(UserRole.Worker, createdUser.Role);
        Assert.True(createdUser.IsActive);
        Assert.Same(createdEmployee, createdUser.Employee);

        Assert.Equal(202, result.Id);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal(UserRole.Worker.ToString(), result.Role);
        Assert.Equal(101, result.EmployeeId);

        _employeeRepository.Verify(repository => repository.AddAsync(It.IsAny<Employee>()), Times.Once);
        _userRepository.Verify(repository => repository.AddAsync(It.IsAny<UserAccount>()), Times.Once);
        _userRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        _jwtTokenService.Verify(service => service.CreateToken(It.IsAny<UserAccount>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsValidationExceptionAndDoesNotPersist()
    {
        _userRepository
            .Setup(repository => repository.GetByEmailAsync("john@example.com"))
            .ReturnsAsync(new UserAccount { Email = "john@example.com" });

        var request = new RegisterRequestDto
        {
            Email = "john@example.com",
            Password = "secret1",
            ConfirmPassword = "secret1",
            Name = "John Doe",
            Age = 28,
            Speciality = "QA Engineer",
            EmploymentDate = new DateTime(2024, 1, 15)
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => CreateSut().RegisterAsync(request));

        Assert.Equal("Registration validation failed.", exception.Message);
        Assert.Contains("Email already exists.", exception.Details);
        _employeeRepository.Verify(repository => repository.AddAsync(It.IsAny<Employee>()), Times.Never);
        _userRepository.Verify(repository => repository.AddAsync(It.IsAny<UserAccount>()), Times.Never);
        _userRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_InvalidRequest_ReturnsAllValidationDetails()
    {
        var request = new RegisterRequestDto
        {
            Email = "bad-email",
            Password = "123",
            ConfirmPassword = "456",
            Name = " ",
            Age = 0,
            Speciality = " ",
            EmploymentDate = default
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => CreateSut().RegisterAsync(request));

        Assert.Equal("Registration validation failed.", exception.Message);
        Assert.Contains("Email is invalid.", exception.Details);
        Assert.Contains("Password must contain at least 6 characters.", exception.Details);
        Assert.Contains("Password confirmation does not match.", exception.Details);
        Assert.Contains("Employee name is required.", exception.Details);
        Assert.Contains("Employee age must be between 1 and 120.", exception.Details);
        Assert.Contains("Employee speciality is required.", exception.Details);
        Assert.Contains("Employment date is required.", exception.Details);
        _userRepository.Verify(repository => repository.GetByEmailAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwtResponse()
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(30);
        var user = new UserAccount
        {
            Id = 7,
            Email = "john@example.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Worker,
            EmployeeId = 11,
            IsActive = true
        };

        _userRepository
            .Setup(repository => repository.GetByEmailAsync("john@example.com"))
            .ReturnsAsync(user);

        _passwordService
            .Setup(service => service.VerifyPassword("secret1", "hashed-password"))
            .Returns(true);

        _jwtTokenService
            .Setup(service => service.CreateToken(user))
            .Returns(new JwtTokenResult
            {
                AccessToken = "jwt-token",
                ExpiresAtUtc = expiresAtUtc
            });

        var result = await CreateSut().LoginAsync(new LoginRequestDto
        {
            Email = "  JOHN@EXAMPLE.COM ",
            Password = "secret1"
        });

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Equal(expiresAtUtc, result.ExpiresAtUtc);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal(UserRole.Worker.ToString(), result.Role);
        Assert.Equal(11, result.EmployeeId);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var user = new UserAccount
        {
            Email = "john@example.com",
            PasswordHash = "hashed-password",
            IsActive = true
        };

        _userRepository
            .Setup(repository => repository.GetByEmailAsync("john@example.com"))
            .ReturnsAsync(user);

        _passwordService
            .Setup(service => service.VerifyPassword("wrong-password", "hashed-password"))
            .Returns(false);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateSut().LoginAsync(new LoginRequestDto
        {
            Email = "john@example.com",
            Password = "wrong-password"
        }));

        Assert.Equal("Invalid email or password.", exception.Message);
        _jwtTokenService.Verify(service => service.CreateToken(It.IsAny<UserAccount>()), Times.Never);
    }
}
