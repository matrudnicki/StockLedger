namespace StockLedger.Contracts;

/// <summary>Jeden ruch w kartotece towaru</summary>
public class StockMovementDto
{
    /// <summary>Data dokumentu</summary>
    public DateOnly Date { get; set; }
    /// <summary>Numer dokumentu, np. WZ/2026/0003</summary>
    public string DocumentNumber { get; set; } = string.Empty;
    /// <summary>Rodzaj dokumentu: "PZ", "WZ", "MM", "PW" albo "RW"</summary>
    public string DocumentType { get; set; } = string.Empty;
    /// <summary>Ilość w ruchu (zawsze dodatnia)</summary>
    public decimal Quantity { get; set; }
    /// <summary>Zmiana stanu: dodatnia dla przychodu (PZ, PW), ujemna dla rozchodu (WZ, RW), zero dla MM</summary>
    public decimal BalanceChange { get; set; }
    /// <summary>Stan towaru po tym ruchu</summary>
    public decimal BalanceAfter { get; set; }
    /// <summary>Wartość ruchu w zł: wartość przyjęcia albo koszt rozchodu</summary>
    public decimal Value { get; set; }
    /// <summary>Pełny kod lokalizacji źródłowej (WZ, MM, RW) albo null</summary>
    public string? FromLocationCode { get; set; }
    /// <summary>Pełny kod lokalizacji docelowej (PZ, MM, PW) albo null</summary>
    public string? ToLocationCode { get; set; }
}