using InnovateTaskManager.WebPages.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebPages.Models;

namespace InnovateTaskManager.WebPages.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public AccountController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var client = _httpClientFactory.CreateClient();
        var authBaseUrl = _configuration["AuthBaseUrl"];

        var response = await client.PostAsJsonAsync(
            $"{authBaseUrl}/api/auth/login",
            new
            {
                email = model.Email,
                password = model.Password
            });

        if (!response.IsSuccessStatusCode)
        {
            model.ErrorMessage = "Неверный email или пароль";
            return View(model);
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

        HttpContext.Session.SetString("jwt", result!.AccessToken);

        return RedirectToAction("Index", "Tasks");
    }

    private sealed class LoginResponse
    {
        public string AccessToken { get; set; } = "";
    }
}