namespace Kleinunternehmer.Client.Models;

public sealed class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public bool IsActive { get; set; }
    public string[] EffectiveRoles { get; set; } = [];
    public bool AuthentikLinked { get; set; }
}

public sealed class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
}

public sealed class PermissionDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

public sealed class EffectivePermissionsResponse
{
    public int UserId { get; set; }
    public string Email { get; set; } = "";
    public string[] EffectivePermissions { get; set; } = [];
}