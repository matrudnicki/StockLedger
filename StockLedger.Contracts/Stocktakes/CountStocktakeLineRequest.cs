namespace StockLedger.Contracts;

/// <summary>Wpisanie policzonej ilości do linii inwentaryzacji (linię wskazuje adres żądania)</summary>
public class CountStocktakeLineRequest
{
    /// <summary>Policzona ilość w jednostce towaru, nieujemna</summary>
    public decimal CountedQuantity { get; set; }
}