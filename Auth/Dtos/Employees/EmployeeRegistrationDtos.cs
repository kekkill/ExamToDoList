namespace Auth.Dtos.Employees;

public sealed class CreateEmployeeForRegistrationRequestDto
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Speciality { get; set; } = string.Empty;

    public DateTime EmploymentDate { get; set; }
}

public sealed class CreateEmployeeForRegistrationResponseDto
{
    public int EmployeeId { get; init; }
}