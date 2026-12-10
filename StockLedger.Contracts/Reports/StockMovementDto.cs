namespace StockLedger.Contracts.StockLot;

public class StockMovementDto
{
    public DateOnly Date { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BalanceChange { get; set; }
    public decimal BalanceAfter { get; set; }
    public decimal Value { get; set; }
    public string? FromLocationCode { get; set; }
    public string? ToLocationCode { get; set; }
}