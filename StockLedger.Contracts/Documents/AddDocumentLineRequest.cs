namespace StockLedger.Contracts.Documents;
/// <summary>
/// Nowa linia roboczego dokumentu. Które pola są potrzebne, zależy od rodzaju dokumentu:
/// PZ: Sku, Quantity, UnitPrice, LocationCode i ExpiryDate (gdy towar ma termin);
/// WZ: Sku i Quantity; MM: Sku, Quantity, SourceLocationCode i LocationCode.
/// </summary>
public class AddDocumentLineRequest
{
    public string Sku { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? LocationCode { get; set; }
    public string? SourceLocationCode { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}