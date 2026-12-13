namespace StockLedger.Core;

/// <summary>Jeden ruch w kartotece towaru: który dokument, ile, za ile, skąd i dokąd</summary>
public class StockMovement
{
    internal StockMovement(
        Document document,
        MovementType type,
        Product product,
        Quantity quantity,
        Money value,
        Location? from,
        Location? to)
    {
        Document = document;
        Type = type;
        Product = product;
        Quantity = quantity;
        Value = value;
        From = from;
        To = to;
        BalanceAfter = Quantity.Zero(product.Unit);
    }
    /// <summary>Dokument, który spowodował ruch</summary>
    public Document Document { get; }
    /// <summary>Data dokumentu</summary>
    public DateOnly Date => Document.Date;
    /// <summary>Numer dokumentu, np. WZ/2026/0003</summary>
    public string DocumentNumber => Document.Number ?? string.Empty;
    /// <summary>Rodzaj ruchu</summary>
    public MovementType Type { get; }
    /// <summary>Towar</summary>
    public Product Product { get; }
    /// <summary>Ilość w ruchu (zawsze dodatnia)</summary>
    public Quantity Quantity { get; }
    /// <summary>Wartość ruchu: wartość przyjęcia albo koszt wydania (przy przesunięciu zero)</summary>
    public Money Value { get; }
    /// <summary>Lokalizacja, z której towar zszedł (WZ, MM), albo null</summary>
    public Location? From { get; }
    /// <summary>Lokalizacja, do której towar trafił (PZ, MM), albo null</summary>
    public Location? To { get; }
    /// <summary>Stan towaru po tym ruchu (ustawia go kartoteka)</summary>
    public Quantity BalanceAfter { get; internal set; }
    /// <summary>Zmiana stanu: dodatnia dla przychodu, ujemna dla rozchodu, zero dla przesunięcia</summary>
    public decimal BalanceChange
    {
        get
        {
            if (Type == MovementType.Receipt)
            {
                return Quantity.Value;
            }
            if (Type == MovementType.Issue)
            {
                return -Quantity.Value;
            }
            return 0m;
        }
    }
    /// <summary>Zwraca stan po zastosowaniu tego ruchu do podanego stanu</summary>
    internal Quantity ApplyTo(Quantity balance)
    {
        if (Type == MovementType.Receipt)
        {
            return balance + Quantity;
        }
        if (Type == MovementType.Issue)
        {
            return balance - Quantity;
        }
        return balance;
    }
}