namespace StockLedger.Core;

/// <summary>Strefa z lokalizacjami w pliku danych</summary>
internal sealed class ZoneData
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<LocationData> Locations { get; set; } = new();
}