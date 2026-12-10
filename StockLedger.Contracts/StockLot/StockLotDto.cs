namespace StockLedger.Contracts.StockLot;

/// <summary>
/// Partia towaru leżąca w magazynie
/// </summary>
public class StockLotDto
{
    public string Number { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string LocationCode { get; set; } = string.Empty;
    public decimal Quantity { get; set; } 
    public string Unit  { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateOnly ReceivedOn { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}