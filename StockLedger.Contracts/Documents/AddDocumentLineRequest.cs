namespace StockLedger.Contracts;

/// <summary>
/// Nowa linia roboczego dokumentu. Które pola są potrzebne, zależy od rodzaju dokumentu:
/// PZ: Sku, Quantity, UnitPrice, LocationCode i ExpiryDate (gdy towar ma termin);
/// WZ: Sku i Quantity; MM: Sku, Quantity, SourceLocationCode i LocationCode.
/// </summary>
public class AddDocumentLineRequest
{
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Ilość w jednostce towaru, większa od zera</summary>
    public decimal Quantity { get; set; }
    /// <summary>Cena zakupu za jednostkę w zł (tylko PZ)</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>Pełny kod lokalizacji docelowej, np. MAG1/A/A-01 (PZ i MM)</summary>
    public string? LocationCode { get; set; }
    /// <summary>Pełny kod lokalizacji źródłowej (tylko MM)</summary>
    public string? SourceLocationCode { get; set; }
    /// <summary>Termin ważności (tylko PZ, wymagany dla towarów z terminem)</summary>
    public DateOnly? ExpiryDate { get; set; }
}