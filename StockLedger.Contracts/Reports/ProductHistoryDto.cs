using StockLedger.Contracts.StockLot;

namespace StockLedger.Contracts;

public class ProductHistoryDto
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public List<StockMovementDto> Movements { get; set; } = new();
}