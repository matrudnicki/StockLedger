namespace StockLedger.Contracts.Stocktakes;

public class StocktakeDto
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public string WarehouseCode { get; set; } = string.Empty;
    public string? LocationCode { get; set; }
    public List<StocktakeLineDto> Lines { get; set; } = new();
    public List<string> AdjustmentDocumentNumbers { get; set; } = new();
}