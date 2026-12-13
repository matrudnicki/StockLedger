namespace StockLedger.Core;

/// <summary>
/// Zmienia wartość enuma na obiekt naszej strategii wyceny
/// </summary>
public static class ValuationMethods
{
    /// <summary>Zwraca strategię wyceny dla podanej metody</summary>
    /// <param name="type">Metoda wyceny towaru</param>
    /// <exception cref="ArgumentOutOfRangeException">Gdy metoda jest nieznana</exception>
    public static IValuationMethod For(ValuationType type)
    {
        if (type == ValuationType.Fifo)
        {
            return new FifoValuation();
        }

        if (type == ValuationType.WeightedAverage)
        {
            return new WeightedAverageValuation();
        }

        throw new ArgumentOutOfRangeException(nameof(type), type, "Nieznana metoda wyceny.");
    }
}