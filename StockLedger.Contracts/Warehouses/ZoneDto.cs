namespace StockLedger.Contracts;

public class ZoneDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<LocationDto> Location { get; set; } = new();
}