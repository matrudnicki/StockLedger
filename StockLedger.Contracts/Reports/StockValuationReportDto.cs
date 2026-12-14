namespace StockLedger.Contracts;

/// <summary>Raport stanu i wartości magazynu: każdy towar osobno plus suma</summary>
public class StockValuationReportDto
{
    /// <summary>Stan i wartość każdego towaru</summary>
    public List<StockSummaryDto> Items { get; set; } = new();
    /// <summary>Łączna wartość magazynu w zł</summary>
    public decimal TotalValue { get; set; }
}