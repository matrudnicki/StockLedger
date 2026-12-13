namespace StockLedger.Contracts;

/// <summary>Pozycja listy kompletacyjnej: ile towaru zdjąć z której partii i lokalizacji</summary>
public class PickListItemDto
{
    /// <summary>Numer linii dokumentu (od zera), której dotyczy pozycja</summary>
    public int LineIndex { get; set; }

    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>Numer partii, np. L-000001</summary>
    public string LotNumber { get; set; } = string.Empty;

    /// <summary>Pełny kod lokalizacji, z której zdjęto towar</summary>
    public string LocationCode { get; set; } = string.Empty;

    /// <summary>Zdjęta ilość</summary>
    public decimal Quantity { get; set; }

    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>Koszt zdjętej ilości w zł</summary>
    public decimal Cost { get; set; }
}