using AuthService.API.Models;

namespace AuthService.API.Services;

public interface IUserService
{
    UserInfo? Validate(string username, string password);
}
