using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using InnovateTaskManager.WebPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

[Authorize(Roles = "Admin")]
public sealed class EmployeesController : Controller
{
    private const long MaxAvatarSizeInBytes = 2 * 1024 * 1024;

    private static readonly HashSet<string> AllowedAvatarExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png",
        ".jpg",
        ".jpeg",
        ".bmp",
        ".gif",
        ".webp"
    };

    private readonly IEmployeesClient _employeesClient;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(IEmployeesClient employeesClient, ILogger<EmployeesController> logger)
    {
        _employeesClient = employeesClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search = null,
        int? ageFrom = null,
        int? ageTo = null,
        DateTime? employmentDateFrom = null,
        DateTime? employmentDateTo = null,
        int page = 1,
        int pageSize = 10)
    {
        var filter = new EmployeeSearchModel
        {
            Search = search,
            AgeFrom = ageFrom,
            AgeTo = ageTo,
            EmploymentDateFrom = employmentDateFrom,
            EmploymentDateTo = employmentDateTo,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var employees = await _employeesClient.SearchAsync(filter);
            return View(new EmployeesIndexViewModel
            {
                Filter = filter,
                Employees = employees
            });
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(new EmployeesIndexViewModel
            {
                Filter = filter,
                Employees = PagedResult<EmployeeDto>.Empty(page, pageSize)
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        return View(await _employeesClient.GetByIdAsync(id));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EmployeeEditModel
        {
            EmploymentDate = DateTime.Today
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeEditModel model)
    {
        if (!ValidateAvatar(model.Avatar))
        {
            return View(model);
        }

        try
        {
            var employee = await _employeesClient.CreateAsync(model);

            if (model.Avatar is { Length: > 0 })
            {
                await TryUploadAvatarAsync(employee.Id, model.Avatar);
            }

            _logger.LogInformation("Created employee {EmployeeId}", employee.Id);
            return RedirectToAction(nameof(Index));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _employeesClient.GetByIdAsync(id);

        return View(new EmployeeEditModel
        {
            Id = employee.Id,
            Name = employee.Name,
            Age = employee.Age,
            Speciality = employee.Speciality,
            EmploymentDate = employee.EmploymentDate
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EmployeeEditModel model)
    {
        if (!ValidateAvatar(model.Avatar))
        {
            return View(model);
        }

        try
        {
            var employee = await _employeesClient.UpdateAsync(model.Id, model);

            if (model.Avatar is { Length: > 0 })
            {
                await TryUploadAvatarAsync(employee.Id, model.Avatar);
            }

            _logger.LogInformation("Updated employee {EmployeeId}", employee.Id);
            return RedirectToAction(nameof(Index));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        return View(await _employeesClient.GetByIdAsync(id));
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _employeesClient.DeleteAsync(id);
        _logger.LogInformation("Deleted employee {EmployeeId}", id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Avatar(int id)
    {
        var avatar = await _employeesClient.GetAvatarAsync(id);
        if (avatar.Content is null || avatar.Content.Length == 0)
        {
            return PlaceholderAvatar();
        }

        return File(avatar.Content, avatar.ContentType);
    }

    private async Task TryUploadAvatarAsync(int employeeId, IFormFile avatar)
    {
        try
        {
            await _employeesClient.UploadAvatarAsync(employeeId, avatar);
            _logger.LogInformation("Uploaded avatar for employee {EmployeeId}. Size: {Size}", employeeId, avatar.Length);
        }
        catch (WebClientException exception)
        {
            _logger.LogWarning(exception, "Could not upload avatar for employee {EmployeeId}", employeeId);
            TempData["WarningMessage"] = "Employee was saved, but avatar was not uploaded: " + exception.Message;
        }
    }

    private bool ValidateAvatar(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return true;
        }

        if (file.Length > MaxAvatarSizeInBytes)
        {
            ModelState.AddModelError(nameof(EmployeeEditModel.Avatar), "Avatar size must be less than or equal to 2 MB.");
            return false;
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedAvatarExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(EmployeeEditModel.Avatar), "Avatar must be an image file: png, jpg, jpeg, bmp, gif or webp.");
            return false;
        }

        return true;
    }

    private FileContentResult PlaceholderAvatar()
    {
        const string svg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="160" height="160" viewBox="0 0 160 160">
          <rect width="160" height="160" rx="32" fill="#e9edff"/>
          <circle cx="80" cy="62" r="30" fill="#3758f9" opacity="0.8"/>
          <path d="M34 140c6-28 24-44 46-44s40 16 46 44" fill="#3758f9" opacity="0.8"/>
        </svg>
        """;

        return File(System.Text.Encoding.UTF8.GetBytes(svg), "image/svg+xml");
    }
}
