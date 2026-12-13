namespace StockLedger.Core;

/// <summary>
/// Wynik wydania towaru: z których partii zdjęto towar i ile to kosztowało
/// </summary>
public sealed class IssueResult
{
    /// <summary>Tworzy wynik wydania</summary>
    /// <param name="product">Wydany towar</param>
    /// <param name="parts">Fragmenty wydania, po jednym na partię</param>
    public IssueResult(Product product, IReadOnlyList<IssuedPart> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        ArgumentNullException.ThrowIfNull(product);
        Product = product;
        Parts = parts;
    }

    /// <summary>Wydany towar</summary>
    public Product Product { get; }
    /// <summary>Fragmenty wydania: z której partii, ile i za ile (podstawa listy kompletacyjnej)</summary>
    public IReadOnlyList<IssuedPart> Parts { get; }
    
    /// <summary>
    /// Łączny koszt wydania (suma kosztów ze wszystkich partii)
    /// </summary>
    public Money TotalCost => Money.Sum(Parts.Select(p => p.Cost));

    /// <summary>
    /// Łączna wydana ilość
    /// </summary>
    public Quantity TotalQuantity
    {
        get
        {
            var total = Quantity.Zero(Product.Unit);
            foreach (var part in Parts)
            {
                total += part.Quantity;
            }
            return total;
        }
    }
        
        
}