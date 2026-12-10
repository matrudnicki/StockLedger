namespace StockLedger.Contracts.Stocktakes;

public class CreateStocktakeRequest
{
    public DateOnly Date { get; set; }
    public string WarehouseCode { get; set; }
    public string? WarehouseName { get; set; } = string.Empty;
    public string? LocationCode { get; set; }
}