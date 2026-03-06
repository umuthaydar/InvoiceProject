namespace HInvoice.Application.DTOs.Dashboard;

public record RevenueDetail(string CurrencyCode, string CurrencySymbol, decimal TotalAmount, int InvoiceCount);
public record RevenueDetailDto(string CurrencyCode, string Symbol, decimal TotalAmount);

public sealed record DashboardSummaryDto
{
    public int TotalInvoices { get; init; }
    public int TotalCustomers { get; init; }

    public List<RevenueDetailDto> Revenues { get; set; } = new();
}
