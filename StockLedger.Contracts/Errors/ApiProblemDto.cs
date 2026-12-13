namespace StockLedger.Contracts;

/// <summary>
/// Odpowiedź błędu z API (format ProblemDetails). Front czyta z niej Detail
/// i pokazuje użytkownikowi.
/// </summary>
public class ApiProblemDto
{
    /// <summary>Kod HTTP, np. 404, 409, 400</summary>
    public int Status { get; set; }
    /// <summary>Krótki tytuł błędu, np. "Nie znaleziono"</summary>
    public string? Title { get; set; }
    /// <summary>Polski komunikat dla użytkownika, np. "Towar o kluczu BRAK nie istnieje."</summary>
    public string? Detail { get; set; }
}