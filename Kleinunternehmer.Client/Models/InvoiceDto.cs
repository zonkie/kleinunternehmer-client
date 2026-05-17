namespace Kleinunternehmer.Client.Models;

public sealed class InvoiceDto
{
    public int Id { get; set; }
    public string? InvoiceNumber { get; set; }
    public string Status { get; set; } = "";
    public InvoiceCustomerDto? Customer { get; set; }
    public string InvoiceDate { get; set; } = "";
    public string? DueDate { get; set; }
    public string NetTotal { get; set; } = "0.00";
    public string TaxTotal { get; set; } = "0.00";
    public string GrossTotal { get; set; } = "0.00";
    public bool SmallBusinessRegulation { get; set; }
    public string? TaxNotice { get; set; }

    public string DisplayNumber => string.IsNullOrWhiteSpace(InvoiceNumber) ? $"Entwurf #{Id}" : InvoiceNumber;
    public string CustomerName => Customer?.Name ?? "";
}

public sealed class InvoiceCustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
}