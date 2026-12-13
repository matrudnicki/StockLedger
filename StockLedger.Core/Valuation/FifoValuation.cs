namespace StockLedger.Core;


/// <summary>
/// Każda partia zachowuje własny koszt
/// </summary>
public sealed class FifoValuation : IValuationMethod
{
    
    /// <inheritdoc />
    public ValuationType Type => ValuationType.Fifo;

    /// <inheritdoc />
    public void PrepareForIssue(IReadOnlyList<StockLot> lots){}
}
