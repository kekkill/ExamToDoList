using System.Diagnostics;
using InnovateTaskManager.WebPages.Models;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Employees");
        }

        if (User.IsInRole("Worker"))
        {
            return RedirectToAction("My", "Tasks");
        }

        return RedirectToAction(nameof(AccessDenied));
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(string? message = null)
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            Message = string.IsNullOrWhiteSpace(message)
                ? "Unexpected error occurred. Please try again later."
                : message
        });
    }
}
