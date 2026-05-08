using Client.Application.Interfaces;
using Client.Application.Models;
using System.Net.Http;

namespace Client.Application.Services;

public sealed class AuthClient : BaseApiClient, IAuthClient
{
    private readonly ISessionService _sessionService;

    public AuthClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task RegisterAsync(
        string email,
        string password,
        string confirmPassword,
        string name,
        int age,
        string speciality,
        DateTime employmentDate)
    {
        await PostAsync<RegisterRequestModel, RegisterResponseModel>(
            "api/auth/register",
            new RegisterRequestModel
            {
                Email = email,
                Password = password,
                ConfirmPassword = confirmPassword,
                Name = name,
                Age = age,
                Speciality = speciality,
                EmploymentDate = employmentDate
            });
    }

    public async Task LoginAsync(string email, string password)
    {
        var response = await PostAsync<LoginRequestModel, LoginResponseModel>(
            "api/auth/login",
            new LoginRequestModel
            {
                Email = email,
                Password = password
            });

        _sessionService.SetSession(
            response.AccessToken,
            response.Email,
            response.ExpiresAtUtc,
            response.Role,
            response.EmployeeId);
    }
}