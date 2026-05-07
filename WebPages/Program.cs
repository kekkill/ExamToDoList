using InnovateTaskManager.WebPages.Middleware;
using InnovateTaskManager.WebPages.Options;
using InnovateTaskManager.WebPages.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.Configure<ServiceUrlOptions>(builder.Configuration.GetSection(ServiceUrlOptions.SectionName));
var serviceUrls = builder.Configuration.GetSection(ServiceUrlOptions.SectionName).Get<ServiceUrlOptions>() ?? new ServiceUrlOptions();
if (string.IsNullOrWhiteSpace(serviceUrls.Api))
{
    throw new InvalidOperationException("ServiceUrls:Api is not configured.");
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAvatarValidator, AvatarValidator>();

builder.Services.AddHttpClient<IAuthClient, AuthClient>(client =>
{
    client.BaseAddress = new Uri(serviceUrls.Api);
});

builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    client.BaseAddress = new Uri(serviceUrls.Api);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Home/Error";
        options.Cookie.Name = "InnovateTaskManager.Web";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 2 * 1024 * 1024;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<WebExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employees}/{action=Index}/{id?}");

app.Run();
