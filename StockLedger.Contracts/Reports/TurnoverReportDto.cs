namespace StockLedger.Contracts;

/// <summary>Raport obrotów w wybranym okresie (od i do włącznie)</summary>
public class TurnoverReportDto
{
    /// <summary>Pierwszy dzień okresu</summary>
    public DateOnly From { get; set; }
    /// <summary>Ostatni dzień okresu</summary>
    public DateOnly To { get; set; }
    /// <summary>Obroty każdego towaru</summary>
    public List<TurnoverItemDto> Items { get; set; } = new();
    /// <summary>Łączna wartość przychodu w zł</summary>
    public decimal TotalReceivedValue { get; set; }
    /// <summary>Łączny koszt rozchodu w zł</summary>
    public decimal TotalIssuedValue { get; set; }
}