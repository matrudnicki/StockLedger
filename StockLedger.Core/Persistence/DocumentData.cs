namespace StockLedger.Core;

/// <summary>Dokument z liniami w pliku danych</summary>
internal sealed class DocumentData
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public DocumentStatus Status { get; set; }
    public string? Number { get; set; }
    public string? ContractorTaxId { get; set; }
    public List<DocumentLineData> Lines { get; set; } = new();
}