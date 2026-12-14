namespace StockLedger.Core;
/// <summary>Linia inwentaryzacji w pliku danych (zamrożony stan, koszt i policzona ilość)</summary>
internal sealed class StocktakeLineData
{
    public string Sku {  get; set; } = string.Empty;
    public string LocationCode {   get; set; } = string.Empty;
    public decimal BookQuantity {  get; set; }
    public decimal UnitCost {   get; set; }
    public DateOnly? ExpiryDate {    get; set; }
    public decimal? CountedQuantity {  get; set; }
}