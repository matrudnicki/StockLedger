namespace StockLedger.Contracts.Stocktakes;

public class StocktakeLineDto
{
    public int Index { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string LocationCode { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal BookQuantity { get; set; }
    public decimal? CountedQuantity { get; set; }
    public decimal? Difference { get; set; }
}