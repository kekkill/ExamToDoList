using Api.Application.Security;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Xunit;

namespace Tests;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void CreateToken_ShouldReturnSignedAndEncryptedCompactJwt()
    {
        var options = Options.Create(new JwtOptions
        {
            Issuer = "tests",
            Audience = "tests",
            SigningKey = "0123456789abcdef0123456789abcdef",
            EncryptionKey = "abcdef0123456789abcdef0123456789",
            AccessTokenLifetimeMinutes = 30
        });
        var user = new UserAccount
        {
            Id = 7,
            Email = "worker@example.com",
            Role = UserRole.Worker,
            EmployeeId = 11,
            IsActive = true
        };
        var service = new JwtTokenService(options);

        var result = service.CreateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.Equal(5, result.AccessToken.Split('.').Length);
        Assert.True(result.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(20));
        Assert.True(result.ExpiresAtUtc <= DateTime.UtcNow.AddMinutes(31));
    }
}
