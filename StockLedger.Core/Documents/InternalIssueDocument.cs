namespace StockLedger.Core;

/// <summary>Rozchód wewnętrzny (RW): towar schodzi z konkretnej lokalizacji bez odbiorcy, np. niedobór albo przeterminowanie</summary>
public class InternalIssueDocument : Document
{
    private List<IssueResult> _results = new();
    /// <summary>Tworzy roboczy dokument RW (bez kontrahenta)</summary>
    /// <param name="date">Data dokumentu</param>
    public InternalIssueDocument(DateOnly date) : base(date, null)
    {
    }
    ///  <inheritdoc />
    public override string Prefix => "RW";
    /// <summary>Wyniki zdjęć, po jednym na linię. Puste przed zaksięgowaniem</summary>
    public IReadOnlyList<IssueResult> Results => _results;
    /// <summary>Łączny koszt rozchodu (znany po zaksięgowaniu)</summary>
    public Money TotalCost
    {
        get
        {
            var total = Money.Zero;
            foreach (var result in _results)
            {
                total += result.TotalCost;
            }
            return total;
        }
    }
    /// <inheritdoc />
    /// <inheritdoc />
    protected override void ValidateLine(DocumentLine line)
    {
        if (line.SourceLocation is null || line.Location is not null)
        {
            throw new ArgumentException("Do RW pasuje tylko linia zdjęcia z lokalizacji (ForWriteOff).", nameof(line));
        }
    }
    /// <inheritdoc />
    protected override void Apply(Stock stock)
    {
        var results = new List<IssueResult>();
        foreach (var line in Lines)
        {
            results.Add(stock.WriteOff(line.Product, line.Quantity, line.SourceLocation!));
        }
        _results = results;
    }
    /// <inheritdoc />
    protected override void AddMovements(Product product, List<StockMovement> movements)
    {
        foreach (var result in _results)
        {
            if (result.Product.Sku == product.Sku)
            {
                AddPartMovements(result, movements);
            }
        }
    }
    
    private void AddPartMovements(IssueResult result, List<StockMovement> movements)
    {
        foreach (var part in result.Parts)
        {
            movements.Add(new StockMovement(this, MovementType.Issue, result.Product, part.Quantity, part.Cost, part.Lot.Location, null));
        }
    }
}