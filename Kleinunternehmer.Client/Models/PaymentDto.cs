namespace Kleinunternehmer.Client.Models;

public sealed class PaymentDto
{
    public int Id { get; set; }
    public string PaymentDate { get; set; } = "";
    public string Amount { get; set; } = "0.00";
    public string Method { get; set; } = "";
    public string Status { get; set; } = "";
}