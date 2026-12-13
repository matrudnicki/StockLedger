namespace StockLedger.Core;

/// <summary>Linia dokumentu w pliku danych</summary>
internal sealed class DocumentLineData
{
    public string Sku { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? LocationCode { get; set; }
    public string? SourceLocationCode { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}