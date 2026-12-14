namespace StockLedger.Core;

/// <summary>Przychód wewnętrzny (PW): towar dochodzi do magazynu bez dostawcy, np. nadwyżka z inwentaryzacji</summary>
public class InternalReceiptDocument : Document
{
    /// <summary>Tworzy roboczy dokument PW (bez kontrahenta)</summary>
    /// <param name="date">Data dokumentu</param>
    public InternalReceiptDocument(DateOnly date) : base(date, null)
    {}
    /// <inheritdoc />
    public override string Prefix => "PW";
    /// <summary>Łączna wartość przychodu (suma wartości linii)</summary>
    public Money TotalValue
    {
        get
        {
            var total = Money.Zero;
            foreach (var line in Lines)
            {
                total +=  line.Value;
            }
            return total;
        }
    }
    /// <inheritdoc />
    protected override void ValidateLine(DocumentLine line)
    {
        if (line.Location is null || line.SourceLocation is not null)
        {
            throw new ArgumentException("Do PW pasuje tylko linia przyjęcia (ForReceipt).", nameof(line));
        }
        if (line.Product.TracksExpiry && line.ExpiryDate is null)
        {
            throw new DomainException($"Towar {line.Product.Sku} wymaga daty ważności.");
        }

        if (line.ExpiryDate is not null && line.ExpiryDate < Date)
        {
            throw new ArgumentException("Data ważności nie może być wcześniejsza niż data dokumentu.", nameof(line));
        }
    }
    /// <inheritdoc />
    protected override void Apply(Stock stock)
    {
        foreach (var line in Lines)
        {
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
                movements.Add(new StockMovement(this, MovementType.Receipt, line.Product, line.Quantity, line.Value, null, line.Location));
            }
        }
    }
}