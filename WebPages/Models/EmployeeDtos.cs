using System.ComponentModel.DataAnnotations;

namespace InnovateTaskManager.WebPages.Models;

public sealed class EmployeeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Speciality { get; set; } = string.Empty;
    public DateTime EmploymentDate { get; set; }
    public bool HasAvatar => !string.IsNullOrWhiteSpace(AvatarFileName);
    public string? AvatarFileName { get; set; }
    public string? AvatarContentType { get; set; }
    public int TasksCount { get; set; }
}

public sealed class EmployeeEditModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(16, 100)]
    public int Age { get; set; }

    [Required, StringLength(150)]
    public string Speciality { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime EmploymentDate { get; set; } = DateTime.Today;

    public IFormFile? Avatar { get; set; }
}

public sealed class EmployeeSearchFilter
{
    public string? Search { get; set; }
    public int? AgeFrom { get; set; }
    public int? AgeTo { get; set; }
    public DateTime? EmploymentDateFrom { get; set; }
    public DateTime? EmploymentDateTo { get; set; }
    public string SortBy { get; set; } = "name";
    public bool SortDescending { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
