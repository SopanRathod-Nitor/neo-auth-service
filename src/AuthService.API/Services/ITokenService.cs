using AuthService.API.Models;

namespace AuthService.API.Services;

public interface ITokenService
{
    (string token, int expiresIn) Generate(UserInfo user);
}
