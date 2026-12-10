namespace StockLedger.Contracts;

/// <summary>Dane nowego towaru wysyłane do API</summary>
public class CreateProductRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Ogólne";
    public string Unit { get; set; } = string.Empty;
    public decimal UnitWeightKg { get; set; }
    public decimal ListPrice { get; set; }
    public decimal MinStock { get; set; }
    public bool TracksExpiry { get; set; }
    public string Valuation { get; set; } = "Fifo";
}