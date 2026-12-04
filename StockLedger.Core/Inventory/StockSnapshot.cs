namespace StockLedger.Core;

/// <summary>
/// Zapamiętany stan magazynu: lista partii oraz ilość i wartość każdej z nich.
/// Służy do cofnięcia nieudanego księgowania dokumentu.
/// </summary>
internal sealed class StockSnapshot
{
    private readonly List<StockLot> _lots;
    private readonly List<Quantity> _quantities = new();
    private readonly List<Money> _values = new();

    internal StockSnapshot(IReadOnlyList<StockLot> lots)
    {
        _lots = new List<StockLot>(lots);

        foreach (var lot in _lots)
        {
            _quantities.Add(lot.RemainingQuantity);
            _values.Add(lot.RemainingValue);
        }
    }

    /// <summary>Partie, które były w magazynie w chwili zrobienia migawki</summary>
    internal IReadOnlyList<StockLot> Lots => _lots;

    /// <summary>Przywraca każdej zapamiętanej partii jej ilość i wartość</summary>
    internal void RestoreLots()
    {
        for (var i = 0; i < _lots.Count; i++)
        {
            _lots[i].RestoreState(_quantities[i], _values[i]);
        }
    }
}