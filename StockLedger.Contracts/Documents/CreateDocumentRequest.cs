namespace StockLedger.Contracts.Documents;

public class CreateDocumentRequest
{
    public DateOnly Date { get; set; }
    public string? ContractorTaxId { get; set; }
}