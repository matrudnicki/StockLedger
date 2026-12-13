namespace StockLedger.Contracts.Stocktakes;

public class CreateStocktakeRequest
{
    public DateOnly Date { get; set; }
    public string WarehouseCode { get; set; }
    public string? LocationCode { get; set; }
}