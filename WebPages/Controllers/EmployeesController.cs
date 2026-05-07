using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using InnovateTaskManager.WebPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

[Authorize]
public sealed class EmployeesController : Controller
{
    private readonly IApiClient _apiClient;
    private readonly IAvatarValidator _avatarValidator;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(IApiClient apiClient, IAvatarValidator avatarValidator, ILogger<EmployeesController> logger)
    {
        _apiClient = apiClient;
        _avatarValidator = avatarValidator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] EmployeeSearchFilter filter, CancellationToken cancellationToken)
    {
        var employees = await _apiClient.SearchEmployeesAsync(filter, cancellationToken);
        return View(new EmployeesIndexViewModel { Filter = filter, Employees = employees });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetEmployeeAsync(id, cancellationToken));
    }

    [HttpGet]
    public IActionResult Create() => View(new EmployeeEditModel { EmploymentDate = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeEditModel model, CancellationToken cancellationToken)
    {
        var avatarError = _avatarValidator.Validate(model.Avatar);
        if (avatarError is not null)
        {
            ModelState.AddModelError(nameof(model.Avatar), avatarError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var employee = await _apiClient.CreateEmployeeAsync(model, cancellationToken);
        if (model.Avatar is not null && model.Avatar.Length > 0)
        {
            await _apiClient.UploadEmployeeAvatarAsync(employee.Id, model.Avatar, cancellationToken);
        }

        _logger.LogInformation("Created employee {EmployeeId}", employee.Id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var employee = await _apiClient.GetEmployeeAsync(id, cancellationToken);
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EmployeeEditModel model, CancellationToken cancellationToken)
    {
        var avatarError = _avatarValidator.Validate(model.Avatar);
        if (avatarError is not null)
        {
            ModelState.AddModelError(nameof(model.Avatar), avatarError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var employee = await _apiClient.UpdateEmployeeAsync(model, cancellationToken);
        if (model.Avatar is not null && model.Avatar.Length > 0)
        {
            await _apiClient.UploadEmployeeAvatarAsync(employee.Id, model.Avatar, cancellationToken);
        }

        _logger.LogInformation("Updated employee {EmployeeId}", employee.Id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetEmployeeAsync(id, cancellationToken));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await _apiClient.DeleteEmployeeAsync(id, cancellationToken);
        _logger.LogInformation("Deleted employee {EmployeeId}", id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Avatar(int id, CancellationToken cancellationToken)
    {
        var avatar = await _apiClient.GetEmployeeAvatarAsync(id, cancellationToken);
        return File(avatar.Content, avatar.ContentType);
    }
}
