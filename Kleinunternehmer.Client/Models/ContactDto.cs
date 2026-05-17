namespace Kleinunternehmer.Client.Models;

public sealed class ContactDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
}