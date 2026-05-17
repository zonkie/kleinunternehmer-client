namespace Kleinunternehmer.Client.Models;

public sealed class CompanySettingsDto
{
    public string? CompanyName { get; set; }
    public string? CompanyOwner { get; set; }
    public string? CompanyStreet { get; set; }
    public string? CompanyPostalCode { get; set; }
    public string? CompanyCity { get; set; }
    public string? CompanyCountry { get; set; }
    public string? CompanyEmail { get; set; }
    public string? CompanyPhone { get; set; }
    public string? CompanyWebsite { get; set; }
    public string? CompanyTaxNumber { get; set; }
    public string? CompanyIban { get; set; }
    public string? CompanyBic { get; set; }
    public string? CompanyBankName { get; set; }
    public string? InvoiceSmallBusinessNotice { get; set; }
    public string? InvoiceLogoPath { get; set; }
}