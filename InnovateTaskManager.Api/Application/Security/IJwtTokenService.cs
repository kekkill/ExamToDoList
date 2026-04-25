using Api.Domain.Entities;

namespace Api.Application.Security;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(UserAccount user);
}