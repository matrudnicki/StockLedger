namespace StockLedger.Contracts.Reports;

public class ExpiryWarningDto
{
    public string LotNumber { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string LocationCode { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int DaysLeft { get; set; }
    public bool IsExpired { get; set; }
}