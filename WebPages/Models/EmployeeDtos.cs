namespace InnovateTaskManager.WebPages.Models;

public sealed class EmployeeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }

    public bool HasAvatar { get; set; }

    public string? AvatarUrl { get; set; }

    public IReadOnlyCollection<EmployeeTaskDto> Tasks { get; set; } = Array.Empty<EmployeeTaskDto>();
}

public sealed class EmployeeEditModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; } = DateTime.Today;

    public IFormFile? Avatar { get; set; }
}

public sealed class EmployeeSearchModel
{
    public string? Search { get; set; }

    public int? AgeFrom { get; set; }

    public int? AgeTo { get; set; }

    public DateTime? EmploymentDateFrom { get; set; }

    public DateTime? EmploymentDateTo { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
