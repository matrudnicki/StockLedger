namespace StockLedger.Contracts;

public class LocationDto
{
    public string Code { get; set; } = string.Empty;
    public string FullCode { get; set; } = string.Empty;
    public decimal MaxLoadKg { get; set; } 
    public decimal LoadKg { get; set; }
    public decimal OccupancyPercent { get; set; }
}