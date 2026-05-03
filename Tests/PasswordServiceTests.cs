using Api.Application.Security;
using Xunit;

namespace Tests;

public class PasswordServiceTests
{
    [Fact]
    public void VerifyPassword_ReturnsTrue_WhenPasswordIsCorrect()
    {
        var service = new PasswordService();

        var hash = service.HashPassword("secret123");
        var result = service.VerifyPassword("secret123", hash);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ReturnsFalse_WhenPasswordIsWrong()
    {
        var service = new PasswordService();

        var hash = service.HashPassword("secret123");
        var result = service.VerifyPassword("wrong-password", hash);

        Assert.False(result);
    }
}
