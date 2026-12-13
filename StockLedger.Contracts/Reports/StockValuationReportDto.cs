using StockLedger.Contracts;

namespace StockLedger.Contracts;

public class StockValuationReportDto
{
    public List<StockSummaryDto> Items { get; set; } = new();
    public decimal TotalValue { get; set; }
}