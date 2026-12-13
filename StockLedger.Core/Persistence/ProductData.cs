namespace StockLedger.Core;

/// <summary>Towar w pliku danych</summary>
internal sealed class ProductData
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Unit Unit { get; set; }
    public decimal UnitWeightKg { get; set; }
    public decimal ListPrice { get; set; }
    public decimal MinStock { get; set; }
    public bool TracksExpiry { get; set; }
    public ValuationType Valuation { get; set; }
    public bool IsActive { get; set; }
}