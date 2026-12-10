namespace StockLedger.Contracts;

/// <summary>
/// Dane nowej lokalizacji (magazyn i strefa wskazuje adres żądania)
/// </summary>
public class CreateLocationRequest
{
    public string Code { get; set; } = string.Empty;
    public decimal MaxLoadKg { get; set; }
}