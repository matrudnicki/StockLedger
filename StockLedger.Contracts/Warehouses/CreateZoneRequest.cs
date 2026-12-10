namespace StockLedger.Contracts;

/// <summary>
/// Dane nowej strefy (magazyn wskazuje adres żądania)
/// </summary>
public class CreateZoneRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}