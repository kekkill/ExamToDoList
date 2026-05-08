using Auth.Application.Interfaces;
using Auth.Application.Security;
using Auth.Application.Services;
using Auth.Data;
using Auth.Data.Repositories;
using Auth.Infrastructure.Clients;
using Auth.Infrastructure.Middleware;
using Auth.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.Configure<InternalServiceOptions>(
    builder.Configuration.GetSection(InternalServiceOptions.SectionName));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AuthDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuthConnection"));
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddSingleton<IPasswordService, PasswordService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

builder.Services.AddHttpClient<IEmployeeClient, EmployeeClient>(client =>
{
    var apiUrl = builder.Configuration["ServiceUrls:Api"];

    if (string.IsNullOrWhiteSpace(apiUrl))
    {
        throw new InvalidOperationException("ServiceUrls:Api is not configured.");
    }

    client.BaseAddress = new Uri(apiUrl);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.Run();