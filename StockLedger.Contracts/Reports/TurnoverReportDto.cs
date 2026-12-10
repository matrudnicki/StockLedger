namespace StockLedger.Contracts.Reports;

public class TurnoverReportDto
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public List<TurnoverItemDto> Items { get; set; } = new();
    public decimal TotalValueReceived { get; set; }
    public decimal TotalIssuedValue { get; set; }
}