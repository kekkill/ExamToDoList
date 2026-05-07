using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

public sealed class HomeController : Controller
{
    [Authorize]
    public IActionResult Index() => RedirectToAction("Index", "Employees");

    [AllowAnonymous]
    public IActionResult Error(string? message)
    {
        ViewData["Message"] = string.IsNullOrWhiteSpace(message)
            ? "Something went wrong. Please try again."
            : message;
        return View();
    }
}
