namespace StockLedger.Contracts.StockLot;

public class StockSummaryDto
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Value { get; set; }
}