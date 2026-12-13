namespace StockLedger.Contracts;

/// <summary>Kontrahent w odpowiedzi API</summary>
public class ContractorDto
{
    /// <summary>NIP zapisany jako same cyfry, np. 1234563218</summary>
    public string TaxId { get; set; } = string.Empty;
    /// <summary>Nazwa firmy</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Rola jako tekst: "Supplier" (dostawca) albo "Customer" (odbiorca)</summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>Adres e-mail albo null, gdy nie podano</summary>
    public string? Email { get; set; }
}