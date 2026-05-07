using System.Security.Claims;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

public sealed class AuthController : Controller
{
    private readonly IAuthClient _authClient;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthClient authClient, ILogger<AuthController> logger)
    {
        _authClient = authClient;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest request, string? returnUrl = null)
    {
        try
        {
            var response = await _authClient.LoginAsync(request);
            await SignInAsync(response);

            _logger.LogInformation("Web login succeeded for {Email} with role {Role}", response.Email, response.Role);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectAfterLogin(response.Role);
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            ViewData["ReturnUrl"] = returnUrl;
            return View(request);
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterRequest
        {
            EmploymentDate = DateTime.Today
        });
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            var response = await _authClient.RegisterAsync(request);
            TempData["SuccessMessage"] = $"Worker account {response.Email} was created. Please sign in.";
            _logger.LogInformation("Web registration succeeded for {Email}", response.Email);
            return RedirectToAction(nameof(Login));
        }
        catch (WebClientException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(request);
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private IActionResult RedirectAfterLogin(string role)
    {
        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "Employees");
        }

        if (string.Equals(role, "Worker", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("My", "Tasks");
        }

        return RedirectToAction("AccessDenied", "Home");
    }

    private Task SignInAsync(AuthResponse response)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, response.Email),
            new(ClaimTypes.Email, response.Email),
            new(ClaimTypes.Role, response.Role),
            new("access_token", response.AccessToken)
        };

        if (response.EmployeeId.HasValue)
        {
            claims.Add(new Claim("employee_id", response.EmployeeId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var properties = new AuthenticationProperties
        {
            IsPersistent = false,
            ExpiresUtc = response.ExpiresAtUtc
        };

        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
    }
}
