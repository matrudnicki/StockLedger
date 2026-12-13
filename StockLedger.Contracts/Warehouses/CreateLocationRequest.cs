namespace StockLedger.Contracts;

/// <summary>Dane nowej lokalizacji (magazyn i strefę wskazuje adres żądania)</summary>
public class CreateLocationRequest
{
    /// <summary>Kod lokalizacji, unikalny w strefie</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Udźwig w kg, większy od zera</summary>
    public decimal MaxLoadKg { get; set; }
}