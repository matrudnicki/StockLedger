namespace StockLedger.Contracts;

/// <summary>Towar w odpowiedzi API</summary>
public class ProductDto
{
    /// <summary>Kod towaru (wielkimi literami)</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Kategoria, np. "Surowce"</summary>
    public string Category { get; set; } = string.Empty;
    /// <summary>Jednostka jako tekst, np. "Kilogram"</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Waga jednej jednostki w kg</summary>
    public decimal UnitWeightKg { get; set; }
    /// <summary>Cena katalogowa w zł</summary>
    public decimal ListPrice { get; set; }
    /// <summary>Minimalny stan w jednostce towaru (poniżej pojawia się ostrzeżenie)</summary>
    public decimal MinStock { get; set; }
    /// <summary>Czy towar ma termin ważności</summary>
    public bool TracksExpiry { get; set; }
    /// <summary>Metoda wyceny jako tekst: "Fifo" albo "WeightedAverage"</summary>
    public string Valuation { get; set; } = string.Empty;
    /// <summary>Czy towar jest aktywny (false = wycofany)</summary>
    public bool IsActive { get; set; }
}