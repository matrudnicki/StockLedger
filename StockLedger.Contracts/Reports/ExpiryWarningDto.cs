namespace StockLedger.Contracts;

/// <summary>Ostrzeżenie: partia jest bliska końca terminu ważności albo już przeterminowana</summary>
public class ExpiryWarningDto
{
    /// <summary>Numer partii, np. L-000001</summary>
    public string LotNumber { get; set; } = string.Empty;
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Pełny kod lokalizacji partii</summary>
    public string LocationCode { get; set; } = string.Empty;
    /// <summary>Pozostała ilość w partii</summary>
    public decimal Quantity { get; set; }
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Termin ważności</summary>
    public DateOnly ExpiryDate { get; set; }
    /// <summary>Ile dni zostało do terminu (0 = termin dzisiaj, liczba ujemna = po terminie)</summary>
    public int DaysLeft { get; set; }
    /// <summary>Czy partia jest już przeterminowana (nie da się jej wydać)</summary>
    public bool IsExpired { get; set; }
}