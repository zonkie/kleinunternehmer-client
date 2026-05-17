namespace Kleinunternehmer.Client.Models;

public sealed class DashboardMetricsDto
{
    public string CurrentYear { get; set; } = "";
    public string RevenueCurrentYear { get; set; } = "0.00";
    public string SmallBusinessThreshold { get; set; } = "25000.00";
    public double SmallBusinessThresholdPercent { get; set; }
    public bool SmallBusinessThresholdWarning { get; set; }
    public int DraftInvoices { get; set; }
    public int FinalInvoices { get; set; }
    public int PaidInvoices { get; set; }
    public int CancelledInvoices { get; set; }
}