namespace StockLedger.Contracts;

/// <summary>Obroty jednego towaru w okresie</summary>
public class TurnoverItemDto
{
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Stan na początek okresu</summary>
    public decimal OpeningQuantity { get; set; }
    /// <summary>Przychód w okresie (PZ i PW)</summary>
    public decimal ReceivedQuantity { get; set; }
    /// <summary>Rozchód w okresie (WZ i RW)</summary>
    public decimal IssuedQuantity { get; set; }
    /// <summary>Stan na koniec okresu</summary>
    public decimal ClosingQuantity { get; set; }
    /// <summary>Wartość przychodu w zł</summary>
    public decimal ReceivedValue { get; set; }
    /// <summary>Koszt rozchodu w zł</summary>
    public decimal IssuedValue { get; set; }
}