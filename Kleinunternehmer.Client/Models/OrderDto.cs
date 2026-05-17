namespace Kleinunternehmer.Client.Models;

public sealed class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public string Status { get; set; } = "";
    public string OrderDate { get; set; } = "";
    public string NetTotal { get; set; } = "0.00";
    public string GrossTotal { get; set; } = "0.00";
}