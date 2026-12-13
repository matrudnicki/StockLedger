namespace StockLedger.Contracts;

/// <summary>Partia towaru leżąca w magazynie</summary>
public class StockLotDto
{
    /// <summary>Numer partii, np. L-000001</summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Pełny kod lokalizacji, np. MAG1/A/A-01</summary>
    public string LocationCode { get; set; } = string.Empty;
    /// <summary>Pozostała ilość</summary>
    public decimal Quantity { get; set; }
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Wartość pozostałej ilości w zł</summary>
    public decimal Value { get; set; }
    /// <summary>Data przyjęcia</summary>
    public DateOnly ReceivedOn { get; set; }
    /// <summary>Termin ważności albo null, gdy towar go nie ma</summary>
    public DateOnly? ExpiryDate { get; set; }
}