namespace Kleinunternehmer.Client.Models;

public sealed class LoginResponse
{
    public string Status { get; set; } = "";
    public UserInfo? User { get; set; }
}

public sealed class UserInfo
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string[] Roles { get; set; } = [];
}