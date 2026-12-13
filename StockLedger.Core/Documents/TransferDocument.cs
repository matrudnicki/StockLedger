namespace StockLedger.Core;

/// <summary>Przesunięcie (MM): towar zmienia lokalizację, a ilość i wartość magazynu zostają te same</summary>
public class TransferDocument : Document
{
    /// <summary>Tworzy roboczy dokument MM (bez kontrahenta)</summary>
    /// <param name="date">Data przesunięcia</param>
    public TransferDocument(DateOnly date) : base(date, null)
    {
    }

    /// <inheritdoc />
    public override string Prefix => "MM";

    /// <inheritdoc />
    protected override void ValidateLine(DocumentLine line)
    {
        if (line.Location is null || line.SourceLocation is null)
        {
            throw new ArgumentException("Do MM pasuje tylko linia przesunięcia (ForTransfer).", nameof(line));
        }
    }

    /// <inheritdoc />
    protected override void Apply(Stock stock)
    {
        foreach (var line in Lines)
        {
            // Obie lokalizacje nie są null, bo sprawdził to ValidateLine.
            stock.Transfer(line.Product, line.Quantity, line.SourceLocation!, line.Location!, Date);
        }
    }
    /// <inheritdoc />
    protected override void AddMovements(Product product, List<StockMovement> movements)
    {
        foreach (var line in Lines)
        {
            if (line.Product.Sku == product.Sku)
            {
                movements.Add(new StockMovement(this, MovementType.Transfer, line.Product,
                    line.Quantity, Money.Zero, line.SourceLocation, line.Location));
            }
        }
    }
}