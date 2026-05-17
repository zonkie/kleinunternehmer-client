namespace Kleinunternehmer.Client.Models;

public sealed class ProductDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string NetPrice { get; set; } = "0.00";
}