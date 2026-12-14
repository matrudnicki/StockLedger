namespace StockLedger.Core;
/// <summary>Inwentaryzacja w pliku danych</summary>
internal sealed class StocktakeData
{
    public Guid Id {  get; set; }
    public DateOnly Date {  get; set; }
    public StocktakeStatus Status {  get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string? LocationCode { get; set; }
    public List<StocktakeLineData> Lines { get; set; } = new();
    public List<Guid> AdjustmentDocumentIds { get; set; } = new();
}