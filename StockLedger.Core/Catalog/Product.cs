namespace StockLedger.Core;


/// <summary>Towar w kartotece magazynowej, identyfikowany przez SKU</summary>
public class Product
{
    private string _name =  string.Empty;
    private Money _listPrice;
    /// <summary>Tworzy towar</summary>
    /// <param name="sku">Kod towaru, zapisywany wielkimi literami</param>
    /// <param name="name">Nazwa, niepusta</param>
    /// <param name="unit">Jednostka miary</param>
    /// <param name="unitWeightKg">Waga jednej jednostki w kg, większa od zera</param>
    /// <param name="listPrice">Cena katalogowa, nieujemna</param>
    /// <param name="tracksExpiry">Czy partie wymagają terminu ważności</param>
    /// <param name="valuation">Metoda wyceny (domyślnie FIFO)</param>
    /// <exception cref="ArgumentException">Gdy SKU albo nazwa jest pusta</exception>
    /// <exception cref="ArgumentOutOfRangeException">Gdy waga jest niedodatnia albo cena ujemna</exception>
    public Product(string sku, string name, Unit unit, decimal unitWeightKg, Money listPrice, bool tracksExpiry = false,
        ValuationType valuation = ValuationType.Fifo)
    {
        Sku = Guard.NotBlank(sku, nameof(sku)).ToUpperInvariant();
        Name = name;
        Unit = unit;
        UnitWeightKg = Guard.Positive(unitWeightKg, nameof(unitWeightKg));
        ListPrice = listPrice;
        TracksExpiry = tracksExpiry;
        Valuation = valuation;
    }

    /// <summary>Unikalny kod towaru (wielkimi literami, aby sld-001 i SLD-001 było traktowane jak jeden towar) </summary>
    public string Sku { get; }

    /// <summary>
    /// Nazwa towaru
    /// </summary>
    /// <exception cref="ArgumentException">Gdy nazwa jest pusta</exception>
    public string Name
    {
        get => _name;
        set => _name = Guard.NotBlank(value, nameof(value));
    }
    
    /// <summary>Jednostka miary produktu</summary>
    public Unit Unit { get; }
    
    
    /// <summary>Waga jednej jednostki produktu w kg</summary>
    public decimal UnitWeightKg { get; }

    
    /// <summary>Domyślna cena sprzedaży</summary>
    /// <exception cref="ArgumentOutOfRangeException">Gdy cena jest ujemna</exception>
    public Money ListPrice
    {
        get => _listPrice;
        set
        {
            if (value < Money.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Cena nie może być ujemna.");
            }
            
            _listPrice = value;
        }
    }
    
    /// <summary>Czy towar ma datę ważności</summary>
    public bool TracksExpiry { get; }
    
    
    /// <summary>Metoda wyceny wartości towaru </summary>
    public ValuationType Valuation { get; }
    
    /// <inheritdoc/>

    public override string ToString() => $"{Sku} {Name}";
}