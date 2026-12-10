namespace StockLedger.Contracts;

/// <summary>
/// Dane nowego magazynu
/// </summary>
public class CreateWarehouseRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}