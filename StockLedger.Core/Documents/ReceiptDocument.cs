namespace StockLedger.Core;

/// <summary>Przyjęcie zewnętrzne (PZ): towar od dostawcy trafia do magazynu jako nowe partie</summary>
public class ReceiptDocument : Document
{
    /// <summary>Tworzy roboczy dokument PZ</summary>
    /// <param name="date">Data przyjęcia</param>
    /// <param name="supplier">Dostawca</param>
    /// <exception cref="DomainException">Gdy kontrahent nie jest dostawcą</exception>
    public ReceiptDocument(DateOnly date, Contractor supplier) : base(date, supplier)
    {
        ArgumentNullException.ThrowIfNull(supplier);

        if (supplier.Type != ContractorType.Supplier)
        {
            throw new DomainException($"Kontrahent {supplier.Name} nie jest dostawcą.");
        }
    }

    /// <inheritdoc />
    public override string Prefix => "PZ";

    /// <summary>Łączna wartość przyjęcia (suma wartości linii)</summary>
    public Money TotalValue
    {
        get
        {
            var total = Money.Zero;
            foreach (var line in Lines)
            {
                total += line.Value;
            }
            return total;
        }
    }

    /// <inheritdoc />
    protected override void ValidateLine(DocumentLine line)
    {
        if (line.Location is null || line.SourceLocation is not null)
        {
            throw new ArgumentException("Do PZ pasuje tylko linia przyjęcia (ForReceipt).", nameof(line));
        }
        if (!line.Product.IsActive)
        {
            throw new DomainException($"Towar {line.Product.Sku} jest wycofany i nie można go przyjąć.");
        }
        if (line.Product.TracksExpiry && line.ExpiryDate is null)
        {
            throw new DomainException($"Towar {line.Product.Sku} wymaga daty ważności.");
        }

        if (line.ExpiryDate is not null && line.ExpiryDate < Date)
        {
            throw new ArgumentException("Data ważności nie może być wcześniejsza niż data przyjęcia.", nameof(line));
        }
    }

    /// <inheritdoc />
    protected override void Apply(Stock stock)
    {
        foreach (var line in Lines)
        {
            // Location nie jest null, bo sprawdził to ValidateLine.
            stock.Receive(line.Product, line.Location!, line.Quantity, line.Value, Date, line.ExpiryDate);
        }
    }
    /// <inheritdoc />
    protected override void AddMovements(Product product, List<StockMovement> movements)
    {
        foreach (var line in Lines)
        {
            if (line.Product.Sku == product.Sku)
            {
                movements.Add(new StockMovement(this, MovementType.Receipt, line.Product,
                    line.Quantity, line.Value, null, line.Location));
            }
        }
    }
}