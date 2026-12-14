namespace StockLedger.Core;

/// <summary>Linia inwentaryzacji: jeden towar w jednej lokalizacji, stan systemowy i policzony</summary>
public class StocktakeLine
{
    internal StocktakeLine(Product product, Location location, Quantity bookQuantity, Money unitCost, DateOnly? expiryDate)
    {
        Product = product;
        Location = location;
        BookQuantity = bookQuantity;
        UnitCost = unitCost;
        ExpiryDate = expiryDate;
    }
    /// <summary>Towar</summary>
    public Product Product { get; }
    /// <summary>Lokalizacja</summary>
    public Location Location { get; }
    /// <summary>Stan w systemie w chwili rozpoczęcia inwentaryzacji</summary>
    public Quantity BookQuantity { get; }
    /// <summary>Koszt jednostkowy, po którym zostanie przyjęta ewentualna nadwyżka</summary>
    public Money UnitCost { get; }
    /// <summary>Termin ważności dla ewentualnej nadwyżki (tylko towary z terminem)</summary>
    public DateOnly? ExpiryDate { get; }
    /// <summary>Policzona ilość albo null, jeśli jeszcze nie policzono</summary>
    public Quantity? CountedQuantity { get; private set; }
    /// <summary>Czy linia jest już policzona</summary>
    public bool IsCounted => CountedQuantity is not null;
    /// <summary>Różnica: policzona minus systemowa (dodatnia = nadwyżka, ujemna = niedobór), null przed policzeniem</summary>
    public decimal? Difference
    {
        get
        {
            if (CountedQuantity is null)
            {
                return null;
            }

            return CountedQuantity.Value.Value - BookQuantity.Value;
        }
    }
    /// <summary>Obciążenie lokalizacji przez policzoną ilość w kg</summary>
    internal decimal CountedLoadKg
    {
        get
        {
            if (CountedQuantity is null)
            {
                return 0m;
            }

            return CountedQuantity.Value.Value * Product.UnitWeightKg;
        }
    }
    /// <summary>Zapisuje policzoną ilość</summary>
    /// <exception cref="UnitMismatchException">Gdy jednostka jest inna niż jednostka towaru</exception>
    internal void SetCountedQuantity(Quantity counted)
    {
        if (counted.Unit != Product.Unit)
        {
            throw new UnitMismatchException(Product.Unit, counted.Unit);
        }

        CountedQuantity = counted;
    }
    /// <summary>Tworzy linię ze stanu magazynu: ilość, koszt jednostkowy i termin dla nadwyżki</summary>
    internal static StocktakeLine FromStock(Stock stock, Product product, Location location, DateOnly date)
    {
        var quantity = stock.GetQuantityAt(product, location);
        var value = stock.GetValueAt(product, location);
        var unitCost = new Money(value.Amount / quantity.Value);

        return new StocktakeLine(product, location, quantity, unitCost, ExpiryForSurplus(stock, product, location, date));
    }
    /// <summary>
    /// Termin dla nadwyżki: najpóźniejszy termin partii tego towaru w lokalizacji,
    /// ale nie wcześniejszy niż dzień inwentaryzacji. Dla towarów bez terminu null
    /// </summary>
    private static DateOnly? ExpiryForSurplus(Stock stock, Product product, Location location, DateOnly date)
    {
        if (!product.TracksExpiry)
        {
            return null;
        }

        var latest = date;
        foreach (var lot in stock.Lots)
        {
            if (lot.Location == location && lot.Product.Sku == product.Sku && lot.ExpiryDate > latest)
            {
                latest = lot.ExpiryDate.Value;
            }
        }
        return latest;
    }
}