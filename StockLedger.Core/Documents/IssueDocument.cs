namespace StockLedger.Core;

/// <summary>Wydanie zewnętrzne (WZ): towar schodzi z magazynu do odbiorcy (FIFO lub FEFO)</summary>
public class IssueDocument : Document
{
    private List<IssueResult> _results = new();

    /// <summary>Tworzy roboczy dokument WZ</summary>
    /// <param name="date">Data wydania</param>
    /// <param name="customer">Odbiorca</param>
    /// <exception cref="DomainException">Gdy kontrahent nie jest odbiorcą</exception>
    public IssueDocument(DateOnly date, Contractor customer) : base(date, customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        if (customer.Type != ContractorType.Customer)
        {
            throw new DomainException($"Kontrahent {customer.Name} nie jest odbiorcą.");
        }
    }

    /// <inheritdoc />
    public override string Prefix => "WZ";

    /// <summary>Wyniki wydań, po jednym na linię (podstawa listy kompletacyjnej). Puste przed zaksięgowaniem</summary>
    public IReadOnlyList<IssueResult> Results => _results;

    /// <summary>Łączny koszt wydania (znany po zaksięgowaniu)</summary>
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
    protected override void ValidateLine(DocumentLine line)
    {
        if (line.Location is not null || line.SourceLocation is not null)
        {
            throw new ArgumentException("Do WZ pasuje tylko linia wydania (ForIssue).", nameof(line));
        }
    }

    /// <inheritdoc />
    protected override void Apply(Stock stock)
    {
        var results = new List<IssueResult>();
        foreach (var line in Lines)
        {
            results.Add(stock.Issue(line.Product, line.Quantity, Date));
        }

        // Zapisujemy wyniki dopiero wtedy, gdy udały się wszystkie linie.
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
        // Jeden ruch na każdą partię, z której zdjęto towar: kartoteka pokazuje dokładnie skąd i za ile.
        foreach (var part in result.Parts)
        {
            movements.Add(new StockMovement(this, MovementType.Issue, result.Product,
                part.Quantity, part.Cost, part.Lot.Location, null));
        }
    }
}