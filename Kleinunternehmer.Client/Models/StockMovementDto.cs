namespace Kleinunternehmer.Client.Models;

public sealed class StockMovementDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Type { get; set; } = "";
    public string Quantity { get; set; } = "0.000";
    public string? Reference { get; set; }
}