namespace StockLedger.Core;

/// <summary>
/// Linia dokumentu: towar, ilość i dane zależne od rodzaju dokumentu.
/// Tworzona przez ForReceipt, ForIssue albo ForTransfer.
/// </summary>
public class DocumentLine
{
    private DocumentLine(
        Product product,
        Quantity quantity,
        Money unitPrice,
        Location? location,
        Location? sourceLocation,
        DateOnly? expiryDate)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity.Unit != product.Unit)
        {
            throw new UnitMismatchException(product.Unit, quantity.Unit);
        }

        Guard.Positive(quantity.Value, nameof(quantity));

        if (unitPrice < Money.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "Cena nie może być ujemna.");
        }

        Product = product;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Location = location;
        SourceLocation = sourceLocation;
        ExpiryDate = expiryDate;
    }

    /// <summary>Towar w linii</summary>
    public Product Product { get; }

    /// <summary>Ilość towaru</summary>
    public Quantity Quantity { get; }

    /// <summary>Cena zakupu za jednostkę (tylko PZ, w pozostałych zero)</summary>
    public Money UnitPrice { get; }

    /// <summary>Lokalizacja docelowa (PZ i MM)</summary>
    public Location? Location { get; }

    /// <summary>Lokalizacja źródłowa (tylko MM)</summary>
    public Location? SourceLocation { get; }

    /// <summary>Data ważności przyjmowanego towaru (tylko PZ)</summary>
    public DateOnly? ExpiryDate { get; }

    /// <summary>Wartość linii: cena jednostkowa razy ilość</summary>
    public Money Value => UnitPrice * Quantity.Value;

    /// <summary>Tworzy linię przyjęcia (PZ)</summary>
    /// <param name="product">Przyjmowany towar</param>
    /// <param name="quantity">Ilość, większa od zera</param>
    /// <param name="unitPrice">Cena zakupu za jednostkę</param>
    /// <param name="location">Lokalizacja, do której trafi towar</param>
    /// <param name="expiryDate">Data ważności, wymagana dla towarów z terminem</param>
    public static DocumentLine ForReceipt(
        Product product,
        Quantity quantity,
        Money unitPrice,
        Location location,
        DateOnly? expiryDate = null)
    {
        ArgumentNullException.ThrowIfNull(location);

        return new DocumentLine(product, quantity, unitPrice, location, null, expiryDate);
    }

    /// <summary>Tworzy linię wydania (WZ). Partie wybiera magazyn (FIFO lub FEFO)</summary>
    /// <param name="product">Wydawany towar</param>
    /// <param name="quantity">Ilość, większa od zera</param>
    public static DocumentLine ForIssue(Product product, Quantity quantity)
    {
        return new DocumentLine(product, quantity, Money.Zero, null, null, null);
    }
    /// <summary>Tworzy linię rozchodu wewnętrznego (RW): zdjęcie towaru z konkretnej lokalizacji</summary>
    /// <param name="product">Zdejmowany towar</param>
    /// <param name="quantity">Ilość, większa od zera</param>
    /// <param name="location">Lokalizacja, z której zdejmujemy towar</param>
    public static DocumentLine ForWriteOff(Product product, Quantity quantity, Location? location)
    {
        ArgumentNullException.ThrowIfNull(location);
        return new DocumentLine(product, quantity, Money.Zero, null, location, null);
    }
    /// <summary>Tworzy linię przesunięcia (MM)</summary>
    /// <param name="product">Przenoszony towar</param>
    /// <param name="quantity">Ilość, większa od zera</param>
    /// <param name="source">Lokalizacja, z której zdejmujemy towar</param>
    /// <param name="destination">Lokalizacja, do której przenosimy towar</param>
    /// <exception cref="ArgumentException">Gdy źródło i cel to ta sama lokalizacja</exception>
    public static DocumentLine ForTransfer(
        Product product,
        Quantity quantity,
        Location source,
        Location destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        if (source == destination)
        {
            throw new ArgumentException("Lokalizacja źródłowa i docelowa muszą być różne.", nameof(destination));
        }

        return new DocumentLine(product, quantity, Money.Zero, destination, source, null);
    }
}