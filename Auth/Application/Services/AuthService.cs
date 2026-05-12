using Auth.Application.Interfaces;
using Auth.Application.Security;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Auth.Domain.Exceptions;
using Auth.Dtos.Auth;

namespace Auth.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAuthUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository,
        IAuthUnitOfWork unitOfWork,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var email = NormalizeEmail(request.Email);
        var password = request.Password ?? string.Empty;
        var confirmPassword = request.ConfirmPassword ?? string.Empty;

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(email))
        {
            errors.Add("Email is required.");
        }
        else if (!email.Contains('@'))
        {
            errors.Add("Email is invalid.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Password is required.");
        }
        else if (password.Length < 6)
        {
            errors.Add("Password must contain at least 6 characters.");
        }

        if (password != confirmPassword)
        {
            errors.Add("Password confirmation does not match.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Employee name is required.");
        }

        if (request.Age <= 0 || request.Age > 120)
        {
            errors.Add("Employee age must be between 1 and 120.");
        }

        if (string.IsNullOrWhiteSpace(request.Speciality))
        {
            errors.Add("Employee speciality is required.");
        }

        if (request.EmploymentDate == default)
        {
            errors.Add("Employment date is required.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Registration validation failed.", errors);
        }

        var existingUser = await _userRepository.GetByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new ValidationException(
                "Registration validation failed.",
                new[] { "Email already exists." });
        }

        var now = DateTime.UtcNow;

        var employee = new Employee
        {
            Name = request.Name.Trim(),
            Age = request.Age,
            Speciality = request.Speciality.Trim(),
            EmploymentDate = request.EmploymentDate.Date,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var user = new UserAccount
        {
            Email = email,
            PasswordHash = _passwordService.HashPassword(password),
            Role = UserRole.Worker,
            IsActive = true,
            CreatedAtUtc = now
        };

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            user.EmployeeId = employee.Id;

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
        });

        return new RegisterResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToString(),
            EmployeeId = employee.Id
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var normalizedEmail = NormalizeEmail(request.Email);
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedEmail) || string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException(
                "Login validation failed.",
                new[] { "Email and password are required." });
        }

        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null || !user.IsActive || !_passwordService.VerifyPassword(password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var token = _jwtTokenService.CreateToken(user);

        return new LoginResponseDto
        {
            AccessToken = token.AccessToken,
            ExpiresAtUtc = token.ExpiresAtUtc,
            Email = user.Email,
            Role = user.Role.ToString(),
            EmployeeId = user.EmployeeId
        };
    }

    private static string NormalizeEmail(string? email)
    {
        return (email ?? string.Empty).Trim().ToLowerInvariant();
    }
}