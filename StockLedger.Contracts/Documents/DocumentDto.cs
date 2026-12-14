using StockLedger.Contracts;

namespace StockLedger.Contracts;

/// <summary>Dokument magazynowy (PZ, WZ, MM, PW albo RW) z liniami</summary>
public class DocumentDto
{
    /// <summary>Identyfikator dokumentu (jest od początku, także w roboczym)</summary>
    public Guid Id { get; set; }
    /// <summary>Numer, np. PZ/2026/0001. Null, dopóki dokument nie jest zaksięgowany</summary>
    public string? Number { get; set; }
    /// <summary>Rodzaj: "PZ", "WZ", "MM", "PW" albo "RW"</summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>Status jako tekst: "Draft", "Posted" albo "Cancelled"</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Data dokumentu</summary>
    public DateOnly Date { get; set; }
    /// <summary>NIP kontrahenta albo null (MM, PW i RW nie mają kontrahenta)</summary>
    public string? ContractorTaxId { get; set; }
    /// <summary>Nazwa kontrahenta albo null</summary>
    public string? ContractorName { get; set; }
    /// <summary>
    /// Wartość dokumentu w zł: dla PZ i PW suma wartości linii,
    /// dla WZ i RW koszt rozchodu (znany po zaksięgowaniu), dla MM zero
    /// </summary>
    public decimal TotalValue { get; set; }
    /// <summary>Linie dokumentu</summary>
    public List<DocumentLineDto> Lines { get; set; } = new();
    /// <summary>Lista kompletacyjna: z których partii i lokalizacji zdjęto towar. Wypełniona tylko w zaksięgowanym WZ</summary>
    public List<PickListItemDto> PickList { get; set; } = new();
}