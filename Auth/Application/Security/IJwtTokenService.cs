using Auth.Domain.Entities;

namespace Auth.Application.Security;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(UserAccount user);
}