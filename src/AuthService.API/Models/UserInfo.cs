namespace AuthService.API.Models;

public sealed class UserInfo
{
    public string Username { get; set; } = string.Empty;
    public IReadOnlyList<string> Roles { get; set; } = [];
    public string Email { get; set; } = string.Empty;
}
