namespace StockLedger.Core;

/// <summary>
/// Korzeń aplikacji: katalog towarów, magazyny, kontrahenci i stan magazynowy.
/// Korzystają z niego program testowy i API.
/// </summary>
public class WarehouseSystem
{
    private readonly List<Product> _products = new();
    private readonly List<Warehouse> _warehouses = new();
    private readonly List<Contractor> _contractors = new();
    private readonly List<Document> _documents = new();
    private readonly List<Document> _postedDocuments = new();
    private readonly List<Stocktake> _stocktakes = new();

    /// <summary>Stan magazynowy (partie towarów)</summary>
    public Stock Stock { get; } = new Stock();

    /// <summary>Wszystkie towary w katalogu</summary>
    public IReadOnlyList<Product> Products => _products;

    /// <summary>Wszystkie magazyny</summary>
    public IReadOnlyList<Warehouse> Warehouses => _warehouses;

    /// <summary>Wszyscy kontrahenci</summary>
    public IReadOnlyList<Contractor> Contractors => _contractors;
    
    /// <summary>Wszystkie dokumenty: robocze, zaksięgowane i anulowane</summary>
    public IReadOnlyList<Document> Documents => _documents;
    /// <summary>Zaksięgowane dokumenty w kolejności księgowania</summary>
    public IReadOnlyList<Document> PostedDocuments => _postedDocuments;
    /// <summary>Wszystkie inwentaryzacje</summary>
    public IReadOnlyList<Stocktake> Stocktakes => _stocktakes;

    /// <summary>Dodaje towar do katalogu</summary>
    /// <exception cref="DuplicateCodeException">Gdy towar o takim SKU już istnieje</exception>
    public Product AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        foreach (var existing in _products)
        {
            if (existing.Sku == product.Sku)
            {
                throw new DuplicateCodeException("Towar", product.Sku);
            }
        }

        _products.Add(product);
        return product;
    }

    /// <summary>Zwraca towar o podanym SKU (wielkość liter nie ma znaczenia)</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego towaru nie ma</exception>
    public Product GetProduct(string sku)
    {
        var normalized = Guard.Code(sku, nameof(sku));

        foreach (var product in _products)
        {
            if (product.Sku == normalized)
            {
                return product;
            }
        }

        throw new EntityNotFoundException("Towar", normalized);
    }
        /// <summary>
    /// Wyszukuje towary po fragmencie SKU lub nazwy i po kategorii.
    /// Puste kryterium nie filtruje. Wycofane towary są pomijane, chyba że includeInactive jest true
    /// </summary>
    public IReadOnlyList<Product> FindProducts(string? search, string? category, bool includeInactive)
    {
        var result = new List<Product>();
        foreach (var product in _products)
        {
            if (MatchesFilter(product, search, category, includeInactive))
            {
                result.Add(product);
            }
        }
        return result;
    }

    /// <summary>Usuwa towar bez historii ruchów. Towar z historią można tylko wycofać</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego towaru nie ma</exception>
    /// <exception cref="DomainException">Gdy towar występuje w dokumencie albo leży w magazynie</exception>
    public void RemoveProduct(string sku)
    {
        var product = GetProduct(sku);

        if (HasHistory(product))
        {
            throw new DomainException($"Towar {product.Sku} ma historię ruchów, można go tylko wycofać.");
        }

        _products.Remove(product);
    }

    private static bool MatchesFilter(Product product, string? search, string? category, bool includeInactive)
    {
        if (!includeInactive && !product.IsActive)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(search) && !product.MatchesText(search.Trim()))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(category)
            && !string.Equals(product.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private bool HasHistory(Product product)
    {
        foreach (var document in _documents)
        {
            foreach (var line in document.Lines)
            {
                if (line.Product.Sku == product.Sku)
                {
                    return true;
                }
            }
        }

        foreach (var lot in Stock.Lots)
        {
            if (lot.Product.Sku == product.Sku)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Tworzy i dodaje magazyn</summary>
    /// <exception cref="DuplicateCodeException">Gdy magazyn o takim kodzie już istnieje</exception>
    public Warehouse AddWarehouse(string code, string name)
    {
        var normalized = Guard.Code(code, nameof(code));

        foreach (var existing in _warehouses)
        {
            if (existing.Code == normalized)
            {
                throw new DuplicateCodeException("Magazyn", normalized);
            }
        }

        var warehouse = new Warehouse(normalized, name);
        _warehouses.Add(warehouse);
        return warehouse;
    }

    /// <summary>Zwraca magazyn o podanym kodzie</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego magazynu nie ma</exception>
    public Warehouse GetWarehouse(string code)
    {
        var normalized = Guard.Code(code, nameof(code));

        foreach (var warehouse in _warehouses)
        {
            if (warehouse.Code == normalized)
            {
                return warehouse;
            }
        }

        throw new EntityNotFoundException("Magazyn", normalized);
    }

    /// <summary>Zwraca lokalizację po pełnym kodzie w postaci MAGAZYN/STREFA/LOKALIZACJA</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiej lokalizacji nie ma</exception>
    public Location GetLocation(string fullCode)
    {
        var normalized = Guard.Code(fullCode, nameof(fullCode));

        foreach (var warehouse in _warehouses)
        {
            foreach (var location in warehouse.Locations)
            {
                if (location.FullCode == normalized)
                {
                    return location;
                }
            }
        }

        throw new EntityNotFoundException("Lokalizacja", normalized);
    }

    /// <summary>Dodaje kontrahenta</summary>
    /// <exception cref="DuplicateCodeException">Gdy kontrahent o takim NIP już istnieje</exception>
    public Contractor AddContractor(Contractor contractor)
    {
        ArgumentNullException.ThrowIfNull(contractor);

        foreach (var existing in _contractors)
        {
            if (existing.TaxId == contractor.TaxId)
            {
                throw new DuplicateCodeException("Kontrahent", contractor.TaxId);
            }
        }

        _contractors.Add(contractor);
        return contractor;
    }

    /// <summary>Zwraca kontrahenta o podanym NIP (z myślnikami albo bez)</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego kontrahenta nie ma</exception>
    public Contractor GetContractor(string taxId)
    {
        var normalized = Contractor.NormalizeNip(Guard.NotBlank(taxId, nameof(taxId)));

        foreach (var contractor in _contractors)
        {
            if (contractor.TaxId == normalized)
            {
                return contractor;
            }
        }

        throw new EntityNotFoundException("Kontrahent", normalized);
    }
    /// <summary>Tworzy roboczy dokument PZ od dostawcy o podanym NIP</summary>
    /// <exception cref="EntityNotFoundException">Gdy nie ma kontrahenta o takim NIP</exception>
    /// <exception cref="DomainException">Gdy kontrahent nie jest dostawcą</exception>
    public ReceiptDocument CreateReceipt(DateOnly date, string supplierTaxId)
    {
        var document = new ReceiptDocument(date, GetContractor(supplierTaxId));
        _documents.Add(document);
        return document;
    }

    /// <summary>Tworzy roboczy dokument WZ dla odbiorcy o podanym NIP</summary>
    /// <exception cref="EntityNotFoundException">Gdy nie ma kontrahenta o takim NIP</exception>
    /// <exception cref="DomainException">Gdy kontrahent nie jest odbiorcą</exception>
    public IssueDocument CreateIssue(DateOnly date, string customerTaxId)
    {
        var document = new IssueDocument(date, GetContractor(customerTaxId));
        _documents.Add(document);
        return document;
    }

    /// <summary>Tworzy roboczy dokument MM</summary>
    public TransferDocument CreateTransfer(DateOnly date)
    {
        var document = new TransferDocument(date);
        _documents.Add(document);
        return document;
    }

    /// <summary>Zwraca dokument o podanym identyfikatorze</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego dokumentu nie ma</exception>
    public Document GetDocument(Guid id)
    {
        foreach (var document in _documents)
        {
            if (document.Id == id)
            {
                return document;
            }
        }

        throw new EntityNotFoundException("Dokument", id.ToString());
    }

    /// <summary>Księguje dokument o podanym identyfikatorze na stanie magazynu</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego dokumentu nie ma</exception>
    public Document PostDocument(Guid id)
    {
        var document = GetDocument(id);
        document.Post(Stock);
        _postedDocuments.Add(document);
        return document;
    }
    /// <summary>
    /// Kartoteka towaru: ruchy z dokumentów zaksięgowanych przez PostDocument,
    /// w kolejności księgowania, ze stanem po każdym ruchu
    /// </summary>
    /// <exception cref="EntityNotFoundException">Gdy takiego towaru nie ma</exception>
    public IReadOnlyList<StockMovement> GetProductHistory(string sku)
    {
        var product = GetProduct(sku);
        var history = new List<StockMovement>();
        var balance = Quantity.Zero(product.Unit);

        foreach (var document in _postedDocuments)
        {
            foreach (var movement in document.GetMovements(product))
            {
                balance = movement.ApplyTo(balance);
                movement.BalanceAfter = balance;
                history.Add(movement);
            }
        }

        return history;
    }
    /// <summary>Aktywne towary z ustawionym minimum, których stan spadł poniżej minimum</summary>
    public IReadOnlyList<Product> GetLowStockProducts()
    {
        var result = new List<Product>();
        foreach (var product in _products)
        {
            if (product.IsActive && product.MinStock > 0 && Stock.GetQuantity(product).Value < product.MinStock)
            {
                result.Add(product);
            }
        }
        return result;
    }
    /// <summary>Obroty każdego towaru w okresie od from do to (włącznie)</summary>
    /// <exception cref="ArgumentException">Gdy początek okresu jest późniejszy niż koniec</exception>
    public IReadOnlyList<TurnoverItem> GetTurnover(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            throw new ArgumentException("Początek okresu nie może być późniejszy niż koniec.", nameof(from));
        }
        var result = new List<TurnoverItem>();
        foreach (var product in _products)
        {
            result.Add(TurnoverItem.FromHistory(product, GetProductHistory(product.Sku), from, to));
        }
        return result;
    }
    /// <summary>Rozpoczyna inwentaryzację magazynu albo jednej jego lokalizacji (gdy locationCode nie jest puste)</summary>
    /// <exception cref="EntityNotFoundException">Gdy nie ma takiego magazynu albo lokalizacji</exception>
    /// <exception cref="ArgumentException">Gdy lokalizacja należy do innego magazynu</exception>
    public Stocktake StartStocktake(DateOnly date, string warehouseCode, string? locationCode)
    {
        var warehouse = GetWarehouse(warehouseCode);

        Location? location = null;
        if (!string.IsNullOrWhiteSpace(locationCode))
        {
            location = GetLocation(locationCode);
            if (location.Zone.Warehouse != warehouse)
            {
                throw new ArgumentException(
                    $"Lokalizacja {location.FullCode} nie należy do magazynu {warehouse.Code}.", nameof(locationCode));
            }
        }

        var stocktake = Stocktake.Start(Stock, date, warehouse, location);
        _stocktakes.Add(stocktake);
        return stocktake;
    }
    /// <summary>Zwraca inwentaryzację o podanym identyfikatorze</summary>
    /// <exception cref="EntityNotFoundException">Gdy takiej inwentaryzacji nie ma</exception>
    public Stocktake GetStocktake(Guid id)
    {
        foreach (var stocktake in _stocktakes)
        {
            if (stocktake.Id == id)
            {
                return stocktake;
            }
        }

        throw new EntityNotFoundException("Inwentaryzacja", id.ToString());
    }
    /// <summary>Zatwierdza inwentaryzację: niedobory zdejmuje dokumentem RW, nadwyżki przyjmuje dokumentem PW</summary>
    /// <exception cref="DomainException">Gdy nie wszystko policzono albo stan zmienił się od rozpoczęcia</exception>
    /// <exception cref="LocationCapacityException">Gdy nadwyżki nie zmieszczą się w lokalizacji</exception>
    public Stocktake ApproveStocktake(Guid id)
    {
        var stocktake = GetStocktake(id);
        stocktake.CheckCanApprove(Stock);

        var adjustments = new List<Document>();

        // Najpierw RW: zwalnia miejsce, zanim PW doda nadwyżki.
        var shortages = stocktake.CreateShortageLines();
        if (shortages.Count > 0)
        {
            adjustments.Add(PostAdjustment(CreateInternalIssue(stocktake.Date), shortages));
        }

        var surpluses = stocktake.CreateSurplusLines();
        if (surpluses.Count > 0)
        {
            adjustments.Add(PostAdjustment(CreateInternalReceipt(stocktake.Date), surpluses));
        }

        stocktake.MarkApproved(adjustments);
        return stocktake;
    }
    /// <summary>Tworzy roboczy dokument PW (tylko z inwentaryzacji i przy odczycie danych)</summary>
    internal InternalReceiptDocument CreateInternalReceipt(DateOnly date)
    {
        var document = new InternalReceiptDocument(date);
        _documents.Add(document);
        return document;
    }
    /// <summary>Tworzy roboczy dokument RW (tylko z inwentaryzacji i przy odczycie danych)</summary>
    internal InternalIssueDocument CreateInternalIssue(DateOnly date)
    {
        var document = new InternalIssueDocument(date);
        _documents.Add(document);
        return document;
    }
    private Document PostAdjustment(Document document, List<DocumentLine> lines)
    {
        foreach (var line in lines)
        {
            document.AddLine(line);
        }

        PostDocument(document.Id);
        return document;
    }
    /// <summary>Dodaje inwentaryzację odtworzoną z pliku danych</summary>
    internal void AddRestoredStocktake(Stocktake stocktake)
    {
        _stocktakes.Add(stocktake);
    }
}