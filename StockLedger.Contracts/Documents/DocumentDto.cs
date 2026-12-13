namespace StockLedger.Contracts.Documents;

public class DocumentsDto
{
    public Guid Id { get; set; }
    public string? Number { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string? ContractorTaxId { get; set; }
    public string? ContractorName { get; set; } 
    
    /// <summary>
    /// Wartość dokumentu w zł: dla PZ suma wartości linii, dla WZ koszt wydania, dla MM zero
    /// </summary>
    public decimal TotalValue { get; set; }
    
    /// <summary>
    /// Linie dokumentu
    /// </summary>
    public List<DocumentLineDto> Lines { get; set; } = new();
    
    /// <summary>
    /// Lista kompletacyjna: z których partii i lokalizacji zdjęto towar, wypełniona tylko w zaksięgowanym WZ
    /// </summary>
    public List<PickListItemDto> PickList { get; set; } = new();
}