using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using InnovateTaskManager.WebPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

[Authorize]
public sealed class TasksController : Controller
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IApiClient apiClient, ILogger<TasksController> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] TaskSearchFilter filter, CancellationToken cancellationToken)
    {
        var tasks = await _apiClient.SearchTasksAsync(filter, cancellationToken);
        var employees = await _apiClient.SearchEmployeesAsync(new EmployeeSearchFilter { PageSize = 200 }, cancellationToken);
        return View(new TasksIndexViewModel
        {
            Filter = filter,
            Tasks = tasks,
            Employees = employees.Items
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetTaskAsync(id, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? employeeId, CancellationToken cancellationToken)
    {
        await LoadEmployeesAsync(cancellationToken);
        return View(new TaskEditModel { EmployeeId = employeeId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskEditModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadEmployeesAsync(cancellationToken);
            return View(model);
        }

        var task = await _apiClient.CreateTaskAsync(model, cancellationToken);
        _logger.LogInformation("Created task {TaskId} for employee {EmployeeId}", task.Id, task.EmployeeId);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var task = await _apiClient.GetTaskAsync(id, cancellationToken);
        await LoadEmployeesAsync(cancellationToken);
        return View(new TaskEditModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status,
            Priority = task.Priority,
            EmployeeId = task.EmployeeId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaskEditModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadEmployeesAsync(cancellationToken);
            return View(model);
        }

        var task = await _apiClient.UpdateTaskAsync(model, cancellationToken);
        _logger.LogInformation("Updated task {TaskId}", task.Id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetTaskAsync(id, cancellationToken));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await _apiClient.DeleteTaskAsync(id, cancellationToken);
        _logger.LogInformation("Deleted task {TaskId}", id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEmployeesAsync(CancellationToken cancellationToken)
    {
        var employees = await _apiClient.SearchEmployeesAsync(new EmployeeSearchFilter { PageSize = 200 }, cancellationToken);
        ViewBag.Employees = employees.Items;
    }
}
