namespace StockLedger.Contracts;

/// <summary>
/// Kontrahent w odpowiedzi API
/// </summary>
public class ContractorDto
{
    public string TaxId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Email { get; set; }
    
}