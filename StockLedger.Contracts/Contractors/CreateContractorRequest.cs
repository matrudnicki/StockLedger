namespace StockLedger.Contracts;

/// <summary>
/// Dane potrzebne do dodania  kontrahenta
/// </summary>
public class CreateContractorRequest
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string? Email { get; set; }
}