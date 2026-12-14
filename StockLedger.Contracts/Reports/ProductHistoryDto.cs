namespace StockLedger.Contracts;

/// <summary>Kartoteka towaru: wszystkie ruchy w kolejności księgowania, z saldem po każdym</summary>
public class ProductHistoryDto
{
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Jednostka jako tekst, np. "Kilogram" (wspólna dla wszystkich ruchów)</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Ruchy w kolejności księgowania</summary>
    public List<StockMovementDto> Movements { get; set; } = new();
}