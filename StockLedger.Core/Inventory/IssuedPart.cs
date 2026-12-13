namespace StockLedger.Core;

/// <summary>
/// Fragment wydania: ile zdjęto z jednej partii i jaki był tego koszt
/// </summary>
public sealed class IssuedPart
{
    /// <summary>Tworzy fragment wydania</summary>
    /// <param name="lot">Partia, z której zdjęto towar</param>
    /// <param name="quantity">Zdjęta ilość</param>
    /// <param name="cost">Koszt zdjętej ilości</param>
    public IssuedPart(StockLot lot, Quantity quantity, Money cost)
    {
        Lot = lot;
        Quantity = quantity;
        Cost = cost;
    }
    /// <summary>Partia, z której zdjęto towar</summary>
    public StockLot Lot { get; }
    /// <summary>Zdjęta ilość</summary>
    public Quantity Quantity { get; }
    /// <summary>Koszt zdjętej ilości</summary>
    public Money Cost { get; }
}