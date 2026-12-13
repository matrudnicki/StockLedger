namespace StockLedger.Contracts;

/// <summary>Linia inwentaryzacji: stan w systemie i stan policzony dla towaru w lokalizacji</summary>
public class StocktakeLineDto
{
    /// <summary>Numer linii liczony od zera (potrzebny do wpisania policzonej ilości)</summary>
    public int Index { get; set; }
    /// <summary>Kod towaru</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>Pełny kod lokalizacji</summary>
    public string LocationCode { get; set; } = string.Empty;
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Stan w systemie w chwili rozpoczęcia inwentaryzacji</summary>
    public decimal BookQuantity { get; set; }
    /// <summary>Stan policzony albo null, jeśli jeszcze nie policzono</summary>
    public decimal? CountedQuantity { get; set; }
    /// <summary>Różnica: policzona minus systemowa (dodatnia = nadwyżka, ujemna = niedobór), null przed policzeniem</summary>
    public decimal? Difference { get; set; }
}