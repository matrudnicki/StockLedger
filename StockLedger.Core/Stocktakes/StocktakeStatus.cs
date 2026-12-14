namespace StockLedger.Core;
/// <summary>Status inwentaryzacji</summary>
public enum StocktakeStatus
{
    /// <summary>Otwarta: trwa liczenie</summary>
    Open,
    /// <summary>Zatwierdzona: różnice zaksięgowane dokumentami PW i RW</summary>
    Approved,
    /// <summary>Anulowana: nic nie zmieniła w magazynie</summary>
    Cancelled
}