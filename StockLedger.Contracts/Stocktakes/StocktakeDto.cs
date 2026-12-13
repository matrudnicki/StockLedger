namespace StockLedger.Contracts;

/// <summary>Inwentaryzacja lokalizacji albo całego magazynu</summary>
public class StocktakeDto
{
    /// <summary>Identyfikator inwentaryzacji</summary>
    public Guid Id { get; set; }
    /// <summary>Data inwentaryzacji</summary>
    public DateOnly Date { get; set; }
    /// <summary>Status jako tekst: "Open" (trwa liczenie), "Approved" (zatwierdzona) albo "Cancelled"</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Kod inwentaryzowanego magazynu</summary>
    public string WarehouseCode { get; set; } = string.Empty;
    /// <summary>Pełny kod lokalizacji albo null, gdy inwentaryzacja obejmuje cały magazyn</summary>
    public string? LocationCode { get; set; }
    /// <summary>Linie do policzenia</summary>
    public List<StocktakeLineDto> Lines { get; set; } = new();
    /// <summary>Numery dokumentów PW i RW utworzonych przy zatwierdzeniu (puste przed zatwierdzeniem)</summary>
    public List<string> AdjustmentDocumentNumbers { get; set; } = new();
}