using AuthService.API.Models;

namespace AuthService.API.Services;

public sealed class UserService : IUserService
{
    private static readonly IReadOnlyList<HardcodedUser> Users =
    [
        new("admin", "Admin@123", "admin@neo.local", ["admin", "user"]),
        new("user",  "User@123",  "user@neo.local",  ["user"]),
    ];

    public UserInfo? Validate(string username, string password)
    {
        var match = Users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)
            && u.Password == password);

        return match is null ? null : new UserInfo
        {
            Username = match.Username,
            Email    = match.Email,
            Roles    = match.Roles,
        };
    }

    private sealed record HardcodedUser(
        string Username, string Password,
        string Email, IReadOnlyList<string> Roles);
}
