namespace StockLedger.Contracts;

public class WarehouseDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<ZoneDto> Zones { get; set; } = new ();
}