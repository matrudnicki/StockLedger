namespace StockLedger.Contracts;

/// <summary>Linia dokumentu</summary>
public class DocumentLineDto
{
    /// <summary>Numer linii liczony od zera (potrzebny do usunięcia linii)</summary>
    public int Index { get; set; }
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Ilość</summary>
    public decimal Quantity { get; set; }
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Cena za jednostkę w zł (PZ i PW, w pozostałych zero)</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>Wartość linii w zł: cena razy ilość (PZ i PW, w pozostałych zero)</summary>
    public decimal Value { get; set; }
    /// <summary>Pełny kod lokalizacji docelowej (PZ, PW i MM) albo null</summary>
    public string? LocationCode { get; set; }
    /// <summary>Pełny kod lokalizacji źródłowej (MM i RW) albo null</summary>
    public string? SourceLocationCode { get; set; }
    /// <summary>Termin ważności przyjmowanego towaru (PZ i PW) albo null</summary>
    public DateOnly? ExpiryDate { get; set; }
}