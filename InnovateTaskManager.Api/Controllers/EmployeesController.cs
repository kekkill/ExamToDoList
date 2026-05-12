using Api.Application.Interfaces;
using Api.Domain.Exceptions;
using Api.Dtos.Common;
using Api.Dtos.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<EmployeeListItemDto>>> Search(
        string? search = null,
        int? ageFrom = null,
        int? ageTo = null,
        DateTime? employmentDateFrom = null,
        DateTime? employmentDateTo = null,
        string? sortBy = "name",
        bool sortDescending = false,
        int page = 1,
        int pageSize = 10)
    {
        var request = new EmployeeSearchDto
        {
            Search = search,
            AgeFrom = ageFrom,
            AgeTo = ageTo,
            EmploymentDateFrom = employmentDateFrom,
            EmploymentDateTo = employmentDateTo,
            SortBy = sortBy,
            SortDescending = sortDescending,
            Page = page,
            PageSize = pageSize
        };

        var response = await _employeeService.SearchAsync(request);

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDetailsDto>> GetById(int id)
    {
        var response = await _employeeService.GetByIdAsync(id);

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDetailsDto>> Create(CreateEmployeeDto request)
    {
        var response = await _employeeService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeDetailsDto>> Update(
        int id,
        UpdateEmployeeDto request)
    {
        var response = await _employeeService.UpdateAsync(id, request);

        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _employeeService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPost("{id:int}/avatar")]
    public async Task<IActionResult> UploadAvatar(int id, IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Avatar file is required.");
        }

        await using var memoryStream = new MemoryStream();

        await file.CopyToAsync(memoryStream);

        await _employeeService.UploadAvatarAsync(
            id,
            memoryStream.ToArray(),
            Path.GetFileName(file.FileName),
            ResolveImageContentType(file.FileName, file.ContentType));

        return NoContent();
    }

    [HttpGet("{id:int}/avatar")]
    public async Task<IActionResult> GetAvatar(int id)
    {
        try
        {
            var (content, contentType) = await _employeeService.GetAvatarAsync(id);

            return File(content, contentType);
        }
        catch (NotFoundException exception)
            when (exception.Message.Contains("Avatar", StringComparison.OrdinalIgnoreCase))
        {
            return NoContent();
        }
    }

    private static string ResolveImageContentType(
        string fileName,
        string? browserContentType)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".bmp" => "image/bmp",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ when !string.IsNullOrWhiteSpace(browserContentType) => browserContentType,
            _ => "application/octet-stream"
        };
    }
}