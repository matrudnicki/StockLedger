namespace StockLedger.Contracts;

/// <summary>Dane nowego roboczego dokumentu (rodzaj wskazuje adres: receipts, issues albo transfers)</summary>
public class CreateDocumentRequest
{
    /// <summary>Data dokumentu</summary>
    public DateOnly Date { get; set; }
    /// <summary>NIP kontrahenta: dostawcy dla PZ, odbiorcy dla WZ. Dla MM pomijany</summary>
    public string? ContractorTaxId { get; set; }
}