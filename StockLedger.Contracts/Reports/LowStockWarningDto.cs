namespace StockLedger.Contracts.Reports;

public class LowStockWarningDto
{
    public string Sku { get; set; } =string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal MintStock { get; set; }
    public string Unit { get; set; } = string.Empty;
}