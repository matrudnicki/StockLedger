namespace StockLedger.Core;

/// <summary>Nadaje numery dokumentów w postaci PREFIKS/ROK/NNNN, osobno dla każdego prefiksu i roku</summary>
public static class DocumentNumbering
{
    private static readonly Dictionary<string, int> _counters = new();
    private static readonly object _lock = new();

    /// <summary>Zwraca następny numer, np. PZ/2026/0001, i zwiększa licznik</summary>
    /// <param name="prefix">Rodzaj dokumentu, np. PZ</param>
    /// <param name="year">Rok daty dokumentu</param>
    public static string Next(string prefix, int year)
    {
        var code = Guard.Code(prefix, nameof(prefix));
        var key = $"{code}/{year}";

        lock (_lock)
        {
            var number = 1;
            if (_counters.ContainsKey(key))
            {
                number = _counters[key] + 1;
            }

            _counters[key] = number;
            return $"{key}/{number:D4}";
        }
    }
}