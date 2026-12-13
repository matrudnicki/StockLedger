namespace StockLedger.Contracts;

/// <summary>Dane nowego towaru wysyłane do API</summary>
public class CreateProductRequest
{
    /// <summary>Kod towaru (wielkość liter bez znaczenia)</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Nazwa towaru</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Kategoria (domyślnie "Ogólne")</summary>
    public string Category { get; set; } = "Ogólne";
    /// <summary>Jednostka: Piece, Kilogram, Gram, Liter albo Milliliter</summary>
    public string Unit { get; set; } = string.Empty;
    /// <summary>Waga jednej jednostki w kg, większa od zera</summary>
    public decimal UnitWeightKg { get; set; }
    /// <summary>Cena katalogowa w zł, nieujemna</summary>
    public decimal ListPrice { get; set; }
    /// <summary>Minimalny stan w jednostce towaru, nieujemny (0 = bez ostrzeżeń)</summary>
    public decimal MinStock { get; set; }
    /// <summary>Czy towar ma termin ważności</summary>
    public bool TracksExpiry { get; set; }
    /// <summary>Metoda wyceny: Fifo albo WeightedAverage</summary>
    public string Valuation { get; set; } = "Fifo";
}