namespace StockLedger.Contracts;

/// <summary>Magazyn ze strefami i lokalizacjami</summary>
public class WarehouseDto
{
    /// <summary>Kod magazynu, np. MAG1</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Nazwa magazynu</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Strefy magazynu</summary>
    public List<ZoneDto> Zones { get; set; } = new();
}