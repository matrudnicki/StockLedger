namespace StockLedger.Contracts.Reports;

public class TurnoverItemDto
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal OpeningQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal ClosingQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal ReceivedValue { get; set; }
    public decimal IssuedValue { get; set; }
}