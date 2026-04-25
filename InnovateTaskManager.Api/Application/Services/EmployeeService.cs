using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos.Common;
using Api.Dtos.Employees;
using Api.Dtos.Tasks;

namespace Api.Application.Services;

public sealed class EmployeeService : IEmployeeService
{
    private const int MaxAvatarSizeInBytes = 2 * 1024 * 1024;

    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<PagedResultDto<EmployeeListItemDto>> SearchAsync(EmployeeSearchDto request)
    {
        NormalizeSearch(request);

        var (items, totalCount) = await _employeeRepository.SearchAsync(request);

        return new PagedResultDto<EmployeeListItemDto>
        {
            Items = items.Select(MapListItem).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EmployeeDetailsDto> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdWithTasksAsync(id);

        if (employee is null)
        {
            throw new NotFoundException("Employee was not found.");
        }

        return MapDetails(employee);
    }

    public async Task<EmployeeDetailsDto> CreateAsync(CreateEmployeeDto request)
    {
        ValidateEmployee(request.Name, request.Age, request.Speciality, request.EmploymentDate);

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

        await _employeeRepository.AddAsync(employee);
        await _employeeRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Employee {EmployeeName} with id {EmployeeId} was created",
            employee.Name,
            employee.Id);

        return MapDetails(employee);
    }

    public async Task<EmployeeDetailsDto> UpdateAsync(int id, UpdateEmployeeDto request)
    {
        ValidateEmployee(request.Name, request.Age, request.Speciality, request.EmploymentDate);

        var employee = await _employeeRepository.GetTrackedByIdAsync(id);

        if (employee is null)
        {
            throw new NotFoundException("Employee was not found.");
        }

        employee.Name = request.Name.Trim();
        employee.Age = request.Age;
        employee.Speciality = request.Speciality.Trim();
        employee.EmploymentDate = request.EmploymentDate.Date;
        employee.UpdatedAtUtc = DateTime.UtcNow;

        await _employeeRepository.SaveChangesAsync();

        _logger.LogInformation("Employee with id {EmployeeId} was updated", employee.Id);

        var updatedEmployee = await _employeeRepository.GetByIdWithTasksAsync(id)
            ?? throw new NotFoundException("Employee was not found.");

        return MapDetails(updatedEmployee);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _employeeRepository.GetTrackedByIdAsync(id);

        if (employee is null)
        {
            throw new NotFoundException("Employee was not found.");
        }

        _employeeRepository.Remove(employee);
        await _employeeRepository.SaveChangesAsync();

        _logger.LogInformation("Employee with id {EmployeeId} was deleted", id);
    }

    public async Task UploadAvatarAsync(int id, byte[] content, string fileName, string contentType)
    {
        if (content.Length == 0)
        {
            throw new ValidationException("Avatar file is empty.");
        }

        if (content.Length > MaxAvatarSizeInBytes)
        {
            throw new ValidationException("Avatar size must be less than or equal to 2 MB.");
        }

        if (string.IsNullOrWhiteSpace(contentType) ||
            !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException("Only image files are allowed.");
        }

        var employee = await _employeeRepository.GetTrackedByIdAsync(id);

        if (employee is null)
        {
            throw new NotFoundException("Employee was not found.");
        }

        employee.AvatarBytes = content;
        employee.AvatarFileName = fileName;
        employee.AvatarContentType = contentType;
        employee.UpdatedAtUtc = DateTime.UtcNow;

        await _employeeRepository.SaveChangesAsync();

        _logger.LogInformation("Avatar for employee with id {EmployeeId} was uploaded", id);
    }

    public async Task<(byte[] Content, string ContentType)> GetAvatarAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee is null)
        {
            throw new NotFoundException("Employee was not found.");
        }

        if (employee.AvatarBytes is null || string.IsNullOrWhiteSpace(employee.AvatarContentType))
        {
            throw new NotFoundException("Avatar was not found.");
        }

        return (employee.AvatarBytes, employee.AvatarContentType);
    }

    private static void NormalizeSearch(EmployeeSearchDto request)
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

    private static void ValidateEmployee(string name, int age, string speciality, DateTime employmentDate)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("Employee name is required.");
        }

        if (age is < 18 or > 100)
        {
            errors.Add("Employee age must be between 18 and 100.");
        }

        if (string.IsNullOrWhiteSpace(speciality))
        {
            errors.Add("Employee speciality is required.");
        }

        if (employmentDate.Date > DateTime.UtcNow.Date)
        {
            errors.Add("Employment date cannot be in the future.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Employee validation failed.", errors);
        }
    }

    private static EmployeeListItemDto MapListItem(Employee employee)
    {
        return new EmployeeListItemDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Age = employee.Age,
            Speciality = employee.Speciality,
            EmploymentDate = employee.EmploymentDate,
            HasAvatar = employee.AvatarBytes is not null,
            AvatarUrl = employee.AvatarBytes is not null ? $"/api/employees/{employee.Id}/avatar" : null
        };
    }

    private static EmployeeDetailsDto MapDetails(Employee employee)
    {
        var employeeTasks = employee.Tasks
            .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
            .ThenBy(x => x.Title)
            .Select(x => new TaskListItemDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                DueDate = x.DueDate,
                Status = x.Status,
                Priority = x.Priority,
                EmployeeId = employee.Id,
                EmployeeName = employee.Name
            })
            .ToArray();

        return new EmployeeDetailsDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Age = employee.Age,
            Speciality = employee.Speciality,
            EmploymentDate = employee.EmploymentDate,
            HasAvatar = employee.AvatarBytes is not null,
            AvatarUrl = employee.AvatarBytes is not null ? $"/api/employees/{employee.Id}/avatar" : null,
            Tasks = employeeTasks
        };
    }
}
