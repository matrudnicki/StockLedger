namespace StockLedger.Contracts.Errors;

/// <summary>
/// Odpowiedź błędu z API (format ProblemDetails). Front czyta z niej Detail
/// i pokazuje użytkownikowi.
/// </summary>
public class ApiProblemDto
{
    public int Status { get; set; }
    public string? Title { get; set; }
    public string? Detail { get; set; }
}