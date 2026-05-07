using System.Security.Claims;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using InnovateTaskManager.WebPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

[Authorize]
public sealed class TasksController : Controller
{
    private readonly ITasksClient _tasksClient;
    private readonly IEmployeesClient _employeesClient;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        ITasksClient tasksClient,
        IEmployeesClient employeesClient,
        ILogger<TasksController> logger)
    {
        _tasksClient = tasksClient;
        _employeesClient = employeesClient;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Index(
        string? search = null,
        int? employeeId = null,
        int? status = null,
        int? priority = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        int page = 1,
        int pageSize = 10)
    {
        var filter = new TaskSearchModel
        {
            Search = search,
            EmployeeId = employeeId,
            Status = status,
            Priority = priority,
            DueDateFrom = dueDateFrom,
            DueDateTo = dueDateTo,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var tasks = await _tasksClient.SearchAsync(filter);
            var employees = await _employeesClient.GetLookupAsync();

            return View(new TasksIndexViewModel
            {
                Filter = filter,
                Tasks = tasks,
                Employees = employees,
                IsWorkerMode = false
            });
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(new TasksIndexViewModel
            {
                Filter = filter,
                Tasks = PagedResult<EmployeeTaskDto>.Empty(page, pageSize),
                Employees = Array.Empty<EmployeeDto>(),
                IsWorkerMode = false
            });
        }
    }

    [Authorize(Roles = "Worker")]
    [HttpGet]
    public async Task<IActionResult> My(
        string? search = null,
        int? status = null,
        int? priority = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        int page = 1,
        int pageSize = 10)
    {
        var filter = new TaskSearchModel
        {
            Search = search,
            Status = status,
            Priority = priority,
            DueDateFrom = dueDateFrom,
            DueDateTo = dueDateTo,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var tasks = await _tasksClient.SearchAsync(filter);
            return View(new TasksIndexViewModel
            {
                Filter = filter,
                Tasks = tasks,
                IsWorkerMode = true
            });
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(new TasksIndexViewModel
            {
                Filter = filter,
                Tasks = PagedResult<EmployeeTaskDto>.Empty(page, pageSize),
                IsWorkerMode = true
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        return View(await _tasksClient.GetByIdAsync(id));
    }

    [Authorize(Roles = "Worker")]
    [HttpGet]
    public async Task<IActionResult> MyDetails(int id)
    {
        return View(await _tasksClient.GetByIdAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(int? employeeId = null)
    {
        await LoadEmployeesAsync();

        return View(new TaskEditModel
        {
            EmployeeId = employeeId ?? 0,
            Status = 1,
            Priority = 2
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(TaskEditModel model)
    {
        try
        {
            var task = await _tasksClient.CreateAsync(model);
            _logger.LogInformation("Created task {TaskId} for employee {EmployeeId}", task.Id, task.EmployeeId);
            return RedirectToAction(nameof(Index));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadEmployeesAsync();
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _tasksClient.GetByIdAsync(id);
        await LoadEmployeesAsync();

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

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(TaskEditModel model)
    {
        try
        {
            var task = await _tasksClient.UpdateAsync(model.Id, model);
            _logger.LogInformation("Updated task {TaskId}", task.Id);
            return RedirectToAction(nameof(Index));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadEmployeesAsync();
            return View(model);
        }
    }

    [Authorize(Roles = "Worker")]
    [HttpGet]
    public async Task<IActionResult> MyEdit(int id)
    {
        var task = await _tasksClient.GetByIdAsync(id);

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

    [Authorize(Roles = "Worker")]
    [HttpPost]
    public async Task<IActionResult> MyEdit(TaskEditModel model)
    {
        var currentEmployeeId = GetCurrentEmployeeId();
        if (currentEmployeeId is null)
        {
            return RedirectToAction("AccessDenied", "Home");
        }

        model.EmployeeId = currentEmployeeId.Value;

        try
        {
            var task = await _tasksClient.UpdateAsync(model.Id, model);
            _logger.LogInformation("Worker updated task {TaskId}", task.Id);
            return RedirectToAction(nameof(My));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        return View(await _tasksClient.GetByIdAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _tasksClient.DeleteAsync(id);
        _logger.LogInformation("Deleted task {TaskId}", id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEmployeesAsync()
    {
        ViewBag.Employees = await _employeesClient.GetLookupAsync();
    }

    private int? GetCurrentEmployeeId()
    {
        var value = User.FindFirstValue("employee_id");
        return int.TryParse(value, out var employeeId) ? employeeId : null;
    }
}
