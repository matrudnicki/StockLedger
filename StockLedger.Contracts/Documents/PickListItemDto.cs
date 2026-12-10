namespace StockLedger.Contracts.Documents;

public class PickListItemDto
{
    public int LineIndex { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public string LocationCode {get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Cost { get; set; }
}