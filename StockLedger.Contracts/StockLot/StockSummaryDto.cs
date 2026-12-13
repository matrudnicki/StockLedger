namespace StockLedger.Contracts;

/// <summary>Stan jednego towaru: łączna ilość i wartość ze wszystkich partii</summary>
public class StockSummaryDto
{
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Łączna ilość</summary>
    public decimal Quantity { get; set; }
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Łączna wartość w zł</summary>
    public decimal Value { get; set; }
}