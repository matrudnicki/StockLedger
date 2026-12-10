namespace StockLedger.Contracts.Documents;

public class DocumentLineDto
{
    public int Index { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Value { get; set; }
    public string? LocationCode { get; set; } = string.Empty;
    public string? SourceLocationName { get; set; } = string.Empty;
    public DateOnly? ExpiryDate { get; set; }
}