namespace StockLedger.Core;

/// <summary>Obroty jednego towaru w okresie: stan początkowy, przychód, rozchód i stan końcowy</summary>
public class TurnoverItem
{
    private TurnoverItem(Product product)
    {
        Product = product;
        ReceivedValue = Money.Zero;
        IssuedValue = Money.Zero;
    }
    /// <summary>Towar</summary>
    public Product Product { get; }
    /// <summary>Stan na początek okresu</summary>
    public decimal OpeningQuantity { get; private set; }
    /// <summary>Przychód w okresie</summary>
    public decimal ReceivedQuantity { get; private set; }
    /// <summary>Rozchód w okresie</summary>
    public decimal IssuedQuantity { get; private set; }
    /// <summary>Stan na koniec okresu: początkowy + przychód - rozchód</summary>
    public decimal ClosingQuantity => OpeningQuantity + ReceivedQuantity - IssuedQuantity;
    /// <summary>Wartość przychodu w okresie</summary>
    public Money ReceivedValue { get; private set; }
    /// <summary>Koszt rozchodu w okresie</summary>
    public Money IssuedValue { get; private set; }
    /// <summary>Liczy obroty towaru z jego kartoteki</summary>
    internal static TurnoverItem FromHistory(Product product, IReadOnlyList<StockMovement> history, DateOnly from, DateOnly to)
    {
        var item = new TurnoverItem(product);

        foreach (var movement in history)
        {
            if (movement.Date < from)
            {
                item.OpeningQuantity += movement.BalanceChange;
            }
            else if (movement.Date <= to)
            {
                item.AddInPeriod(movement);
            }
        }

        return item;
    }
    private void AddInPeriod(StockMovement movement)
    {
        if (movement.Type == MovementType.Receipt)
        {
            ReceivedQuantity += movement.Quantity.Value;
            ReceivedValue += movement.Value;
        }
        if (movement.Type == MovementType.Issue)
        {
            IssuedQuantity += movement.Quantity.Value;
            IssuedValue += movement.Value;
        }
    }
}