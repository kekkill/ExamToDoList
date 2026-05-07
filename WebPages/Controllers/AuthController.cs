using System.Security.Claims;
using InnovateTaskManager.WebPages.Exceptions;
using InnovateTaskManager.WebPages.Models;
using InnovateTaskManager.WebPages.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnovateTaskManager.WebPages.Controllers;

[AllowAnonymous]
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest request, string? returnUrl, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        try
        {
            var response = await _authClient.LoginAsync(request, cancellationToken);
            await SignInAsync(response);
            _logger.LogInformation("Web login succeeded for {Email}", response.Email);
            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? Url.Action("Index", "Employees")! : returnUrl);
        }
        catch (WebClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        try
        {
            var response = await _authClient.RegisterAsync(request, cancellationToken);
            await SignInAsync(response);
            _logger.LogInformation("Web registration succeeded for {Email}", response.Email);
            return RedirectToAction("Index", "Employees");
        }
        catch (WebClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private Task SignInAsync(AuthResponse response)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, response.Name),
            new(ClaimTypes.Email, response.Email),
            new(ClaimTypes.Role, response.Role),
            new("access_token", response.AccessToken)
        };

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
