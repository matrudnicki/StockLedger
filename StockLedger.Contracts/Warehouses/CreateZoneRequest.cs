namespace StockLedger.Contracts;

/// <summary>Dane nowej strefy (magazyn wskazuje adres żądania)</summary>
public class CreateZoneRequest
{
    /// <summary>Kod strefy, unikalny w magazynie</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Nazwa strefy</summary>
    public string Name { get; set; } = string.Empty;
}