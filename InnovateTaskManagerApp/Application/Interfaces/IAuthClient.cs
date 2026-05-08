namespace Client.Application.Interfaces;

public interface IAuthClient
{
    Task RegisterAsync(
        string email,
        string password,
        string confirmPassword,
        string name,
        int age,
        string speciality,
        DateTime employmentDate);

    Task LoginAsync(string email, string password);
}