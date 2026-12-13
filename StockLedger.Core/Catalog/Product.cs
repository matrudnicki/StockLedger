namespace StockLedger.Core;


/// <summary>Towar w kartotece magazynowej, identyfikowany przez SKU</summary>
public class Product
{
    private string _name =  string.Empty;
    private Money _listPrice;
public class Product
{
    private string _name =  string.Empty;
    private Money _listPrice;
    private string _category = "Ogólne";
    private decimal _minStock;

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
    
    /// <summary>Kategoria towaru, np. "Surowce" (domyślnie "Ogólne")</summary>
    /// <exception cref="ArgumentException">Gdy kategoria jest pusta</exception>
    public string Category
    {
        get => _category;
        set => _category = Guard.NotBlank(value, nameof(value));
    }

    /// <summary>Minimalny stan w jednostce towaru. Poniżej pojawia się ostrzeżenie, 0 oznacza brak ostrzeżeń</summary>
    /// <exception cref="ArgumentOutOfRangeException">Gdy wartość jest ujemna</exception>
    public decimal MinStock
    {
        get => _minStock;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Minimalny stan nie może być ujemny.");
            }

            _minStock = value;
        }
    }

    /// <summary>Czy towar jest aktywny. Wycofanego towaru nie można przyjąć na magazyn</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Wycofuje towar (zostaje w kartotece i historii, ale nie można go już przyjmować)</summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>Przywraca wycofany towar</summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>Czy SKU albo nazwa zawiera podany tekst (wielkość liter bez znaczenia)</summary>
    public bool MatchesText(string text)
    {
        return Sku.Contains(text, StringComparison.OrdinalIgnoreCase)
               || Name.Contains(text, StringComparison.OrdinalIgnoreCase);
    }
    
    /// <inheritdoc/>

    public override string ToString() => $"{Sku} {Name}";
}