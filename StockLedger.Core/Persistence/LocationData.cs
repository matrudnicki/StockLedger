namespace StockLedger.Core;

/// <summary>Lokalizacja w pliku danych</summary>
internal sealed class LocationData
{
    public string Code { get; set; } = string.Empty;
    public decimal MaxLoadKg { get; set; }
}