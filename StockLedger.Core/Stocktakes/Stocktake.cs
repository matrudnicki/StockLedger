namespace StockLedger.Core;

/// <summary>
/// Inwentaryzacja całego magazynu albo jednej lokalizacji. Zamraża stan systemowy w chwili rozpoczęcia,
/// a przy zatwierdzeniu różnice stają się dokumentami RW (niedobory) i PW (nadwyżki)
/// </summary>
public class Stocktake
{
    private readonly List<StocktakeLine> _lines;
    private readonly List<Document> _adjustments = new();

    internal Stocktake(DateOnly date, Warehouse warehouse, Location? location, List<StocktakeLine> lines)
    {
        Id = Guid.NewGuid();
        Date = date;
        Warehouse = warehouse;
        Location = location;
        _lines = lines;
        Status = StocktakeStatus.Open;
    }

    /// <summary>Identyfikator inwentaryzacji</summary>
    public Guid Id { get; private set; }

    /// <summary>Data inwentaryzacji (także data dokumentów PW i RW)</summary>
    public DateOnly Date { get; }

    /// <summary>Inwentaryzowany magazyn</summary>
    public Warehouse Warehouse { get; }

    /// <summary>Inwentaryzowana lokalizacja albo null, gdy inwentaryzacja obejmuje cały magazyn</summary>
    public Location? Location { get; }

    /// <summary>Status: otwarta, zatwierdzona albo anulowana</summary>
    public StocktakeStatus Status { get; private set; }

    /// <summary>Linie do policzenia</summary>
    public IReadOnlyList<StocktakeLine> Lines => _lines;

    /// <summary>Dokumenty RW i PW utworzone przy zatwierdzeniu</summary>
    public IReadOnlyList<Document> AdjustmentDocuments => _adjustments;

    /// <summary>Wpisuje policzoną ilość do linii o podanym numerze (liczonym od zera)</summary>
    /// <exception cref="InvalidDocumentStateException">Gdy inwentaryzacja nie jest otwarta</exception>
    public void SetCountedQuantity(int index, Quantity counted)
    {
        RequireOpen("wpisać ilości");

        if (index < 0 || index >= _lines.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Nie ma linii o takim numerze.");
        }

        _lines[index].SetCountedQuantity(counted);
    }

    /// <summary>Anuluje otwartą inwentaryzację</summary>
    /// <exception cref="InvalidDocumentStateException">Gdy inwentaryzacja nie jest otwarta</exception>
    public void Cancel()
    {
        RequireOpen("anulować");
        Status = StocktakeStatus.Cancelled;
    }

    /// <summary>Tworzy inwentaryzację z liniami dla każdego towaru w każdej lokalizacji z zakresu</summary>
    internal static Stocktake Start(Stock stock, DateOnly date, Warehouse warehouse, Location? location)
    {
        var locations = new List<Location>();
        if (location is null)
        {
            locations.AddRange(warehouse.Locations);
        }
        else
        {
            locations.Add(location);
        }

        return new Stocktake(date, warehouse, location, CreateLines(stock, locations, date));
    }

    /// <summary>Sprawdza, czy można zatwierdzić: status, komplet liczenia, niezmieniony stan, udźwig</summary>
    internal void CheckCanApprove(Stock stock)
    {
        RequireOpen("zatwierdzić");

        foreach (var line in _lines)
        {
            if (!line.IsCounted)
            {
                throw new DomainException(
                    $"Nie policzono towaru {line.Product.Sku} w lokalizacji {line.Location.FullCode}.");
            }

            if (stock.GetQuantityAt(line.Product, line.Location) != line.BookQuantity)
            {
                throw new DomainException(
                    "Stan magazynu zmienił się od rozpoczęcia inwentaryzacji. Anuluj ją i rozpocznij nową.");
            }
        }

        CheckCapacity(stock);
    }

    /// <summary>Linie RW: niedobory, zdejmowane z lokalizacji</summary>
    internal List<DocumentLine> CreateShortageLines()
    {
        var result = new List<DocumentLine>();
        foreach (var line in _lines)
        {
            var difference = line.Difference ?? 0m;
            if (difference < 0)
            {
                var shortage = new Quantity(-difference, line.Product.Unit);
                result.Add(DocumentLine.ForWriteOff(line.Product, shortage, line.Location));
            }
        }
        return result;
    }

    /// <summary>Linie PW: nadwyżki, przyjmowane po koszcie jednostkowym z chwili rozpoczęcia</summary>
    internal List<DocumentLine> CreateSurplusLines()
    {
        var result = new List<DocumentLine>();
        foreach (var line in _lines)
        {
            var difference = line.Difference ?? 0m;
            if (difference > 0)
            {
                var surplus = new Quantity(difference, line.Product.Unit);
                result.Add(DocumentLine.ForReceipt(line.Product, surplus, line.UnitCost, line.Location, line.ExpiryDate));
            }
        }
        return result;
    }

    /// <summary>Oznacza inwentaryzację jako zatwierdzoną i zapamiętuje dokumenty korygujące</summary>
    internal void MarkApproved(IReadOnlyList<Document> adjustments)
    {
        _adjustments.AddRange(adjustments);
        Status = StocktakeStatus.Approved;
    }

    /// <summary>Przywraca identyfikator zapisany w pliku (używane tylko przy odczycie danych)</summary>
    internal void RestoreId(Guid id)
    {
        Id = id;
    }

    private static List<StocktakeLine> CreateLines(Stock stock, List<Location> locations, DateOnly date)
    {
        var lines = new List<StocktakeLine>();
        foreach (var location in locations)
        {
            foreach (var product in ProductsAt(stock, location))
            {
                lines.Add(StocktakeLine.FromStock(stock, product, location, date));
            }
        }
        return lines;
    }

    private static List<Product> ProductsAt(Stock stock, Location location)
    {
        var products = new List<Product>();
        foreach (var lot in stock.Lots)
        {
            if (lot.Location == location && !ContainsSku(products, lot.Product.Sku))
            {
                products.Add(lot.Product);
            }
        }
        return products;
    }

    private static bool ContainsSku(List<Product> products, string sku)
    {
        foreach (var product in products)
        {
            if (product.Sku == sku)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Udźwig sprawdzamy dla stanu po korekcie: suma policzonych ilości w lokalizacji</summary>
    private void CheckCapacity(Stock stock)
    {
        foreach (var line in _lines)
        {
            var newLoad = CountedLoadAt(line.Location);
            if (newLoad > line.Location.MaxLoadKg)
            {
                var currentLoad = stock.GetLoadKg(line.Location);
                throw new LocationCapacityException(line.Location, currentLoad, newLoad - currentLoad);
            }
        }
    }

    private decimal CountedLoadAt(Location location)
    {
        var load = 0m;
        foreach (var line in _lines)
        {
            if (line.Location == location)
            {
                load += line.CountedLoadKg;
            }
        }
        return load;
    }

    private void RequireOpen(string action)
    {
        if (Status != StocktakeStatus.Open)
        {
            throw new InvalidDocumentStateException($"Nie można {action}: inwentaryzacja nie jest otwarta.");
        }
    }
}