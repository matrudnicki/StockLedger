namespace StockLedger.Contracts;

/// <summary>Ostrzeżenie: stan towaru spadł poniżej minimum</summary>
public class LowStockWarningDto
{
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Obecna ilość</summary>
    public decimal Quantity { get; set; }
    /// <summary>Minimalny stan</summary>
    public decimal MinStock { get; set; }
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
}