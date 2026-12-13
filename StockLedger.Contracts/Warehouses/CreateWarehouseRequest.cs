namespace StockLedger.Contracts;

/// <summary>Dane nowego magazynu</summary>
public class CreateWarehouseRequest
{
    /// <summary>Kod magazynu, unikalny (wielkość liter bez znaczenia)</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Nazwa magazynu</summary>
    public string Name { get; set; } = string.Empty;
}