namespace Api.Domain.Entities;

public sealed class EmployeeTask
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int Status { get; set; } = 1;

    public int Priority { get; set; } = 2;

    public int EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}