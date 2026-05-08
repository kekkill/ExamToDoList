using System.Security.Claims;

namespace InnovateTaskManager.WebPages.Services;

public sealed class WebSessionService : ISessionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public WebSessionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public string? AccessToken =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue("access_token");

    public string? Email =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);

    public string? Role =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);

    public int? EmployeeId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User.FindFirstValue("employee_id");
            return int.TryParse(value, out var id) ? id : null;
        }
    }
}
