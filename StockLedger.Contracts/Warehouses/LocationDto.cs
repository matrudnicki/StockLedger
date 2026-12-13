namespace StockLedger.Contracts;

/// <summary>Lokalizacja (np. półka) z udźwigiem i obecnym obciążeniem</summary>
public class LocationDto
{
    /// <summary>Kod lokalizacji w strefie, np. A-01</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Pełny kod MAGAZYN/STREFA/LOKALIZACJA, np. MAG1/A/A-01. Tym kodem wskazuje się lokalizację w innych żądaniach</summary>
    public string FullCode { get; set; } = string.Empty;
    /// <summary>Udźwig w kg</summary>
    public decimal MaxLoadKg { get; set; }
    /// <summary>Obecne obciążenie w kg</summary>
    public decimal LoadKg { get; set; }
    /// <summary>Zajętość w procentach (0 do 100), zaokrąglona do jednego miejsca po przecinku</summary>
    public decimal OccupancyPercent { get; set; }
}