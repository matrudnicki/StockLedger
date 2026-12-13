namespace StockLedger.Core;

/// <summary>Kontrahent w pliku danych</summary>
internal sealed class ContractorData
{
    public string Name { get; set; } = string.Empty;
    public ContractorType Type { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string? Email { get; set; }
}