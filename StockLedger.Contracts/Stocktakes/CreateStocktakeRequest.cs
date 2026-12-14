namespace StockLedger.Contracts;

/// <summary>Rozpoczęcie inwentaryzacji: całego magazynu albo jednej lokalizacji</summary>
public class CreateStocktakeRequest
{
    /// <summary>Data inwentaryzacji</summary>
    public DateOnly Date { get; set; }
    /// <summary>Kod magazynu</summary>
    public string WarehouseCode { get; set; } = string.Empty;
    /// <summary>Pełny kod lokalizacji albo null, żeby objąć cały magazyn</summary>
    public string? LocationCode { get; set; }
}