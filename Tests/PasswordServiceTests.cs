using Api.Application.Security;
using Xunit;

namespace Tests;

public sealed class PasswordServiceTests
{
    private readonly PasswordService _passwordService = new();

    [Fact]
    public void HashPassword_ShouldReturnNonPlainTextHashWithExpectedFormat()
    {
        var hash = _passwordService.HashPassword("password123");

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual("password123", hash);
        Assert.Equal(3, hash.Split('.').Length);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordIsCorrect()
    {
        var hash = _passwordService.HashPassword("password123");

        var result = _passwordService.VerifyPassword("password123", hash);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordIsWrong()
    {
        var hash = _passwordService.HashPassword("password123");

        var result = _passwordService.VerifyPassword("wrong-password", hash);

        Assert.False(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-hash")]
    [InlineData("100000.salt.hash.extra")]
    public void VerifyPassword_ShouldReturnFalse_WhenHashFormatIsInvalid(string invalidHash)
    {
        var result = _passwordService.VerifyPassword("password123", invalidHash);

        Assert.False(result);
    }
}
