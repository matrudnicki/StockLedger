namespace StockLedger.Contracts;

/// <summary>Strefa magazynu z lokalizacjami</summary>
public class ZoneDto
{
    /// <summary>Kod strefy, np. A</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Nazwa strefy</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Lokalizacje w strefie</summary>
    public List<LocationDto> Locations { get; set; } = new();
}