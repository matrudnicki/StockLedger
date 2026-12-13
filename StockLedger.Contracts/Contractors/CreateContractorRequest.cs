namespace StockLedger.Contracts;

/// <summary>Dane nowego kontrahenta wysyłane do API</summary>
public class CreateContractorRequest
{
    /// <summary>Nazwa firmy</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Rola: Supplier (dostawca) albo Customer (odbiorca)</summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>NIP, z myślnikami albo bez</summary>
    public string TaxId { get; set; } = string.Empty;
    /// <summary>Adres e-mail (opcjonalny)</summary>
    public string? Email { get; set; }
}