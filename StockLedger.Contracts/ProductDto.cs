namespace StockLedger.Contracts;

public class ProductDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitWeightKg { get; set; }
    public decimal ListPrice { get; set; }
    public bool TracksExpiry { get; set; }
    public string Valuation { get; set; } = string.Empty;
}