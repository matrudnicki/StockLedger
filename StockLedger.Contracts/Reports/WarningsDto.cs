namespace StockLedger.Contracts.Reports;

public class WarningsDto
{
    public DateOnly AsOf { get; set; }
    public int DaysAhead { get; set; }
    public List<LowStockWarningDto> LowStock { get; set; } = new();
    public List<ExpiryWarningDto> ExpiringLots { get; set; } = new();
}