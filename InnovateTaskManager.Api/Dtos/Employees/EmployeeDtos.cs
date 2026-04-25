using Api.Dtos.Tasks;

namespace Api.Dtos.Employees;

public sealed class CreateEmployeeDto
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }
}

public sealed class UpdateEmployeeDto
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }
}

public sealed class EmployeeListItemDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public string Speciality { get; init; } = string.Empty;

    public DateTime EmploymentDate { get; init; }

    public bool HasAvatar { get; init; }

    public string? AvatarUrl { get; init; }
}

public sealed class EmployeeDetailsDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public string Speciality { get; init; } = string.Empty;

    public DateTime EmploymentDate { get; init; }

    public bool HasAvatar { get; init; }

    public string? AvatarUrl { get; init; }

    public IReadOnlyCollection<TaskListItemDto> Tasks { get; init; } = Array.Empty<TaskListItemDto>();
}

public sealed class EmployeeSearchDto
{
    public string? Search { get; set; }

    public int? AgeFrom { get; set; }

    public int? AgeTo { get; set; }

    public DateTime? EmploymentDateFrom { get; set; }

    public DateTime? EmploymentDateTo { get; set; }

    public string? SortBy { get; set; } = "name";

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}