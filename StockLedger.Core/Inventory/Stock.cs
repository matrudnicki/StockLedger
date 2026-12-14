namespace StockLedger.Core;


/// <summary>
/// Stan magazynu: zbiór partii towarów rozłożonych po różnych lokalizacjach
/// </summary>
public class Stock
{
    private readonly List<StockLot> _lots = new();
    
    
    /// <summary>
    /// Wszystkie partie w magazynie
    /// </summary>
    public IReadOnlyList<StockLot> Lots => _lots;

    /// <summary>
    /// Przymuje towar na lokalizację jako nową partię.
    /// </summary>
    /// <param name="product">Przyjmowany towar</param>
    /// <param name="location">Lokalizacja doeclowa</param>
    /// <param name="quantity">Przyjmowana ilość</param>
    /// <param name="totalValue">Wartość całej przyjętej ilości</param>
    /// <param name="receivedOn">Data przyjęcia</param>
    /// <param name="expiryDate">Data ważności, wymagana gdy towar takową posiada</param>
    /// <returns>Utworzona partia</returns>
    /// <exception cref="LocationCapacityException">Gdy lokalizacja nie pomieści towaru</exception>
    public StockLot Receive(
        Product product,
        Location location,
        Quantity quantity,
        Money totalValue,
        DateOnly receivedOn,
        DateOnly? expiryDate = null
        )
    {
        var lot = new StockLot(product, location, quantity, totalValue, receivedOn, expiryDate);
        var currentLoad = GetLoadKg(location);
        if (currentLoad + lot.LoadKg > location.MaxLoadKg)
        {
        throw new LocationCapacityException(location, currentLoad, lot.LoadKg);
        }
        _lots.Add(lot);
        return lot;
    }

    
      /// <summary>Łączna ilość towaru we wszystkich partiach</summary>
    public Quantity GetQuantity(Product product)
    {
        var total = Quantity.Zero(product.Unit);
        foreach (var lot in LotsOf(product))
        {
            total += lot.RemainingQuantity;
        }
        return total;
    }

    /// <summary>Łączna wartość towaru we wszystkich partiach</summary>
    public Money GetValue(Product product)
    {
        var total = Money.Zero;
        foreach (var lot in LotsOf(product))
        {
            total += lot.RemainingValue;
        }
        return total;
    }

    /// <summary>Obecne obciążenie lokalizacji w kg</summary>
    public decimal GetLoadKg(Location location)
    {
        return _lots.Where(lot => lot.Location == location).Sum(lot => lot.LoadKg);
    }
    
    /// <summary>Zajętość lokalizacji w procentach (0 do 100), zaokrąglona do jednego miejsca po przecinku</summary>
    public decimal GetOccupancyPercent(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);

        return Math.Round(GetLoadKg(location) / location.MaxLoadKg * 100, 1);
    }

    /// <summary>Łączna wartość wszystkich partii w magazynie</summary>
    public Money GetTotalValue()
    {
        var total = Money.Zero;
        foreach (var lot in _lots)
        {
            total += lot.RemainingValue;
        }
        return total;
    }

    /// <summary>
    /// Partie z terminem ważności nie późniejszym niż asOf + days, także już przeterminowane.
    /// Posortowane od najkrótszego terminu
    /// </summary>
    /// <param name="asOf">Dzień, na który sprawdzamy</param>
    /// <param name="days">Ile dni naprzód patrzymy</param>
    /// <exception cref="ArgumentOutOfRangeException">Gdy liczba dni jest ujemna</exception>
    public IReadOnlyList<StockLot> GetExpiringLots(DateOnly asOf, int days)
    {
        if (days < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, "Liczba dni nie może być ujemna.");
        }

        var limit = asOf.AddDays(days);
        var result = new List<StockLot>();
        foreach (var lot in _lots)
        {
            if (lot.ExpiryDate is not null && lot.ExpiryDate <= limit)
            {
                result.Add(lot);
            }
        }

        return result.OrderBy(lot => lot.ExpiryDate).ToList();
    }

    /// <summary>
    /// Wydaje towar z magazynu. Zwykłe produkty FIFO, produkty z terminem ważności FEFO.
    /// Partie przeterminowane na dzień wydania są pomijane.
    /// </summary>
    /// <exception cref="InsufficientStockException">Brak wystarczającej ilości towaru</exception>
    public IssueResult Issue(Product product, Quantity quantity, DateOnly issueDate)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Wydawana ilość musi być dodatnia.");
        }

        var candidates = GetPickingOrder(product, issueDate);

        // Najpierw sprawdzamy, potem zmieniamy: przy braku towaru stan zostaje nietknięty.
        CheckAvailable(product, quantity, candidates);

        // Metoda wyceny produktu ustawia koszty partii przed wydaniem.
        ValuationMethods.For(product.Valuation).PrepareForIssue(LotsOf(product));

        var parts = TakeFromLots(quantity, candidates);
        _lots.RemoveAll(lot => lot.IsEmpty);

        return new IssueResult(product, parts);
    }

    /// <summary>Niepuste partie danego produktu</summary>
    private List<StockLot> LotsOf(Product product)
    {
        return _lots.Where(lot => lot.Product.Sku == product.Sku && !lot.IsEmpty).ToList();
    }

    /// <summary>
    /// Partie do wydania w kolejności: FEFO dla towarów z terminem ważności, FIFO dla pozostałych.
    /// Przeterminowane są pomijane.
    /// </summary>
    private List<StockLot> GetPickingOrder(Product product, DateOnly issueDate)
    {
        var usable = LotsOf(product).Where(lot => !lot.IsExpiredOn(issueDate));

        if (product.TracksExpiry)
        {
            // Partia bez terminu (nie powinna się zdarzyć) trafia na koniec kolejki.
            return usable.OrderBy(lot => lot.ExpiryDate ?? DateOnly.MaxValue)
                .ThenBy(lot => lot.ReceivedOn)
                .ToList();
        }

        return usable.OrderBy(lot => lot.ReceivedOn).ToList();
    }

    /// <summary>Rzuca wyjątek, jeśli w podanych partiach jest mniej towaru niż żądano</summary>
    private static void CheckAvailable(Product product, Quantity requested, List<StockLot> candidates)
    {
        var available = Quantity.Zero(product.Unit);
        foreach (var lot in candidates)
        {
            available += lot.RemainingQuantity;
        }

        if (available < requested)
        {
            throw new InsufficientStockException(product, requested, available);
        }
    }

    /// <summary>Zdejmuje żądaną ilość z kolejnych partii i zwraca listę fragmentów wydania</summary>
    private static List<IssuedPart> TakeFromLots(Quantity requested, List<StockLot> candidates)
    {
        var parts = new List<IssuedPart>();
        var left = requested;

        foreach (var lot in candidates)
        {
            if (left.Value == 0)
            {
                break;
            }
            var take = left;
            if (lot.RemainingQuantity < left)
            {
                take = lot.RemainingQuantity;
            }

            var cost = lot.Take(take);
            parts.Add(new IssuedPart(lot, take, cost));
            left -= take;
        }

        return parts;
    }
    /// <summary>Z podanych partii zostawia tylko te, które leżą w danej lokalizacji</summary>
    private static List<StockLot> GetLotsAt(Location location, List<StockLot> lots)
    {
        var result = new List<StockLot>();
        foreach (var lot in lots)
        {
            if (lot.Location == location)
            {
                result.Add(lot);
            }
        }
        return result;
    }

    /// <summary>Rzuca wyjątek, jeśli lokalizacja nie udźwignie dodatkowej ilości towaru </summary>
    private void CheckCapacity(Product product, Quantity quantity, Location location)
    {
        var additionalLoad = quantity.Value * product.UnitWeightKg;
        var currentLoad = GetLoadKg(location);
        if (currentLoad + additionalLoad > location.MaxLoadKg)
        {
            throw new LocationCapacityException(location, currentLoad, additionalLoad);
        }
    }
    /// <summary>
    /// Przenosi towar z jednej lokalizacji do drugiej (przesunięcie MM).
    /// Towar schodzi z partii w lokalizacji źródłowej (FIFO lub FEFO, przeterminowane pomijane),
    /// a w docelowej powstają nowe partie z zachowaną datą przyjęcia, terminem ważności i kosztem.
    /// </summary>
    /// <exception cref="ArgumentException">Gdy lokalizacja źródłowa i docelowa to ta sama lokalizacja</exception>
    /// <exception cref="InsufficientStockException">Gdy w lokalizacji źródłowej jest za mało towaru</exception>
    /// <exception cref="LocationCapacityException">Gdy lokalizacja docelowa nie pomieści towaru</exception>
    public void Transfer(Product product, Quantity quantity, Location source, Location destination, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        if (source == destination)
        {
            throw new ArgumentException($"Lokalizacja źródłowa i docelowa muszą być różne.");
        }

        if (quantity.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Przenoszona ilość musi dodatnia.");
        }
        var candidates = GetLotsAt(source, GetPickingOrder(product, date));
        CheckAvailable(product, quantity, candidates);
        CheckCapacity(product, quantity, destination);
        
        ValuationMethods.For(product.Valuation).PrepareForIssue(LotsOf(product));
        var parts = TakeFromLots(quantity, candidates);

        foreach (var part in parts)
        {
            var movedLot = new StockLot(product, destination, part.Quantity, part.Cost, part.Lot.ReceivedOn,
                part.Lot.ExpiryDate);
            _lots.Add(movedLot);
        }
        _lots.RemoveAll(lot => lot.IsEmpty);
    }
       /// <summary>Ilość towaru leżąca w podanej lokalizacji (także w przeterminowanych partiach)</summary>
    public Quantity GetQuantityAt(Product product, Location location)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(location);

        var total = Quantity.Zero(product.Unit);
        foreach (var lot in GetLotsAt(location, LotsOf(product)))
        {
            total += lot.RemainingQuantity;
        }
        return total;
    }

    /// <summary>Wartość towaru leżącego w podanej lokalizacji</summary>
    public Money GetValueAt(Product product, Location location)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(location);

        var total = Money.Zero;
        foreach (var lot in GetLotsAt(location, LotsOf(product)))
        {
            total += lot.RemainingValue;
        }
        return total;
    }

    /// <summary>
    /// Zdejmuje towar z partii w jednej lokalizacji (rozchód wewnętrzny RW), także z przeterminowanych.
    /// Najpierw partie z najkrótszym terminem, potem najstarsze
    /// </summary>
    /// <exception cref="InsufficientStockException">Gdy w lokalizacji jest za mało towaru</exception>
    public IssueResult WriteOff(Product product, Quantity quantity, Location location)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(location);

        if (quantity.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Zdejmowana ilość musi być dodatnia.");
        }

        var candidates = GetLotsAt(location, GetWriteOffOrder(product));

        // Najpierw sprawdzamy, potem zmieniamy.
        CheckAvailable(product, quantity, candidates);
        ValuationMethods.For(product.Valuation).PrepareForIssue(LotsOf(product));

        var parts = TakeFromLots(quantity, candidates);
        _lots.RemoveAll(lot => lot.IsEmpty);

        return new IssueResult(product, parts);
    }

    /// <summary>Kolejność zdejmowania przy RW: najkrótszy termin (przeterminowane pierwsze), partie bez terminu na końcu</summary>
    private List<StockLot> GetWriteOffOrder(Product product)
    {
        return LotsOf(product)
            .OrderBy(lot => lot.ExpiryDate ?? DateOnly.MaxValue)
            .ThenBy(lot => lot.ReceivedOn)
            .ToList();
    }
    /// <summary>Zapamiętuje obecny stan wszystkich partii, żeby dało się go przywrócić</summary>
    internal StockSnapshot CreateSnapshot()
    {
        return new StockSnapshot(_lots);
    }

    /// <summary>Przywraca stan zapamiętany w migawce: te same partie z tymi samymi ilościami i wartościami</summary>
    internal void Restore(StockSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        snapshot.RestoreLots();
        _lots.Clear();
        _lots.AddRange(snapshot.Lots);
    }
}