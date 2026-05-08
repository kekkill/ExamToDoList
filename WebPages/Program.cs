using InnovateTaskManager.WebPages.Middleware;
using InnovateTaskManager.WebPages.Options;
using InnovateTaskManager.WebPages.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024;
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024;
    options.ValueLengthLimit = 10 * 1024 * 1024;
});

builder.Services.Configure<ServiceUrlOptions>(
    builder.Configuration.GetSection(ServiceUrlOptions.SectionName));

var serviceUrls = builder.Configuration
    .GetSection(ServiceUrlOptions.SectionName)
    .Get<ServiceUrlOptions>() ?? new ServiceUrlOptions();

if (string.IsNullOrWhiteSpace(serviceUrls.Api))
{
    throw new InvalidOperationException("ServiceUrls:Api is not configured.");
}

if (string.IsNullOrWhiteSpace(serviceUrls.Auth))
{
    throw new InvalidOperationException("ServiceUrls:Auth is not configured.");
}

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ISessionService, WebSessionService>();

builder.Services.AddHttpClient<IAuthClient, AuthClient>(client =>
{
    client.BaseAddress = new Uri(serviceUrls.Auth);
});

builder.Services.AddHttpClient<IEmployeesClient, EmployeesClient>(client =>
{
    client.BaseAddress = new Uri(serviceUrls.Api);
});

builder.Services.AddHttpClient<ITasksClient, TasksClient>(client =>
{
    client.BaseAddress = new Uri(serviceUrls.Api);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Home/AccessDenied";

        options.Cookie.Name = "InnovateTaskManager.Web";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseMiddleware<WebExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();