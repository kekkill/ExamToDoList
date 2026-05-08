namespace Client.Application.Models;

public sealed class EmployeeListItemModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }

    public bool HasAvatar { get; set; }

    public string? AvatarUrl { get; set; }

    public byte[]? AvatarBytes { get; set; }
}

public sealed class EmployeeDetailsModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }

    public bool HasAvatar { get; set; }

    public string? AvatarUrl { get; set; }

    public byte[]? AvatarBytes { get; set; }
}

public sealed class SaveEmployeeModel
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }
}

public sealed class EmployeeSearchModel
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 100;
}