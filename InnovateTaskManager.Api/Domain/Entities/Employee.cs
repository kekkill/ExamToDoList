namespace Api.Domain.Entities;

public sealed class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }

    public byte[]? AvatarBytes { get; set; }

    public string? AvatarFileName { get; set; }

    public string? AvatarContentType { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<EmployeeTask> Tasks { get; set; } = new List<EmployeeTask>();
}
