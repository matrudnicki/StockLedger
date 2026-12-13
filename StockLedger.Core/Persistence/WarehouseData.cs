namespace StockLedger.Core;

/// <summary>Magazyn ze strefami w pliku danych</summary>
internal sealed class WarehouseData
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<ZoneData> Zones { get; set; } = new();
}