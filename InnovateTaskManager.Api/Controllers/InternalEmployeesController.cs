using Api.Application.Interfaces;
using Api.Dtos.Employees;
using Api.Dtos.Internal;
using Api.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Controllers;

[ApiController]
[Route("api/internal/employees")]
public sealed class InternalEmployeesController : ControllerBase
{
    private const string ApiKeyHeaderName = "X-Internal-Api-Key";

    private readonly IEmployeeService _employeeService;
    private readonly InternalServiceOptions _internalServiceOptions;

    public InternalEmployeesController(
        IEmployeeService employeeService,
        IOptions<InternalServiceOptions> internalServiceOptions)
    {
        _employeeService = employeeService;
        _internalServiceOptions = internalServiceOptions.Value;
    }

    [HttpPost]
    public async Task<ActionResult<CreateEmployeeForRegistrationResponseDto>> Create(
        CreateEmployeeForRegistrationRequestDto request)
    {
        if (!Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKey) ||
            apiKey != _internalServiceOptions.ApiKey)
        {
            return Unauthorized();
        }

        var employee = await _employeeService.CreateAsync(new CreateEmployeeDto
        {
            Name = request.Name,
            Age = request.Age,
            Speciality = request.Speciality,
            EmploymentDate = request.EmploymentDate
        });

        return Ok(new CreateEmployeeForRegistrationResponseDto
        {
            EmployeeId = employee.Id
        });
    }
}