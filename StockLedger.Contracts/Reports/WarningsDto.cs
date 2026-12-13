namespace StockLedger.Contracts;

/// <summary>Wszystkie ostrzeżenia na dany dzień (do panelu głównego)</summary>
public class WarningsDto
{
    /// <summary>Dzień, na który policzono ostrzeżenia</summary>
    public DateOnly AsOf { get; set; }
    /// <summary>Ile dni naprzód sprawdzano terminy ważności</summary>
    public int DaysAhead { get; set; }
    /// <summary>Towary poniżej minimalnego stanu</summary>
    public List<LowStockWarningDto> LowStock { get; set; } = new();
    /// <summary>Partie z terminem w ciągu DaysAhead dni oraz już przeterminowane</summary>
    public List<ExpiryWarningDto> ExpiringLots { get; set; } = new();
}