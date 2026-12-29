using StockLedger.Api.Mapping;
using StockLedger.Api.Seed;
using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Services;

/// <summary>
/// Jedyny punkt wejścia API do modelu. Model nie jest bezpieczny wątkowo,
/// więc każda operacja wykonuje się pod blokadą.
/// </summary>
public class WarehouseService
{
    private readonly object _lock = new();
    private readonly WarehouseSystem _system;

    /// <summary>Tworzy serwis z danymi demonstracyjnymi</summary>
    public WarehouseService()
    {
        _system = DemoData.Create();
    }

    /// <summary>Towary pasujące do wyszukiwania</summary>
    public List<ProductDto> GetProducts(string? search, string? category, bool includeInactive)
    {
        lock (_lock)
        {
            var result = new List<ProductDto>();
            foreach (var product in _system.FindProducts(search, category, includeInactive))
            {
                result.Add(ProductMapper.ToDto(product));
            }
            return result;
        }
    }

    /// <summary>Towar o podanym SKU</summary>
    public ProductDto GetProduct(string sku)
    {
        lock (_lock)
        {
            return ProductMapper.ToDto(_system.GetProduct(sku));
        }
    }

    /// <summary>Dodaje towar do katalogu</summary>
    public ProductDto AddProduct(CreateProductRequest request)
    {
        lock (_lock)
        {
            var product = new Product(
                request.Sku,
                request.Name,
                ParseUnit(request.Unit),
                request.UnitWeightKg,
                new Money(request.ListPrice),
                request.TracksExpiry,
                ParseValuation(request.Valuation));

            product.Category = request.Category;
            product.MinStock = request.MinStock;
            
            _system.AddProduct(product);
            _repository.Save(_system);
            return ProductMapper.ToDto(product);
        }
    }
    
    /// <summary>
    /// Zmienia nazwę, kategorię, cenę i minimalny stan towaru
    /// </summary>
    public ProductDto UpdateProduct(string sku, UpdateProductRequest request)
    {
        lock (_lock)
        {
            var product = _system.GetProduct(sku);
            CheckProductUpdate(request);

            product.Name = request.Name;
            product.Category = request.Category;
            product.ListPrice = new Money(request.ListPrice);
            product.MinStock = request.MinStock;

            _repository.Save(_system);
            return ProductMapper.ToDto(product);
        }
    }

    private static void CheckProductUpdate(UpdateProductRequest request)
    {
        // Sprawdza wszystko przed zmianą, żeby towar nie został zmieniony w połowicznie
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Category))
        {
            throw new ArgumentException("Nazwa i kategoria nie mogą być puste.");
        }

        if (request.ListPrice < 0 || request.MinStock < 0)
        {
            throw new ArgumentException("Cena i minimalny stan nie mogą być ujemne.");
        }
    }
    
    
    /// <summary>Wycofuje towar, zostaje w historii, ale nie można go już przyjmować</summary>
    public ProductDto DeactivateProduct(string sku)
    {
        lock (_lock)
        {
            var product = _system.GetProduct(sku);
            product.Deactivate();
            _repository.Save(_system);
            return ProductMapper.ToDto(product);
        }
    }
    

    /// <summary>Przywraca wycofany towar</summary>
    public ProductDto ActivateProduct(string sku)
    {
        lock (_lock)
        {
            var product = _system.GetProduct(sku);
            product.Activate();
            _repository.Save(_system);
            return ProductMapper.ToDto(product);
        }
    }
    
    /// <summary>Usuwa towar bez historii ruchów (towar z historią można tylko wycofać)</summary>
    public void RemoveProduct(string sku)
    {
        lock (_lock)
        {
            _system.RemoveProduct(sku);
            _repository.Save(_system);
        }
    }
    
    /// <summary>Wszyscy kontrahenci</summary>
    public List<ContractorDto> GetContractors()
    {
        lock (_lock)
        {
            var result = new List<ContractorDto>();
            foreach (var contractor in _system.Contractors)
            {
                result.Add(ContractorMapper.ToDto(contractor));
            }
            return result;
        }
    }

    /// <summary>Kontrahent o podanym NIP (z "-" lub bez)</summary>
    public ContractorDto GetContractor(string taxId)
    {
        lock (_lock)
        {
            return ContractorMapper.ToDto(_system.GetContractor(taxId));
        }
    }

    /// <summary>Dodaje kontrahenta</summary>
    public ContractorDto AddContractor(CreateContractorRequest request)
    {
        lock (_lock)
        {
            var contractor = new Contractor(
                request.Name,
                ParseContractorType(request.Type),
                request.TaxId,
                request.Email);

            _system.AddContractor(contractor);
            _repository.Save(_system);
            return ContractorMapper.ToDto(contractor);

        }
    }


    /// <summary>
    /// Wszystkie magazyny ze strefami, lokalizacjami i zajetoscia
    /// </summary>
    public List<WarehouseDto> GetWarehouses()
    {
        lock (_lock)
        {
            var result = new List<WarehouseDto>();
            foreach (var warehouse in _system.Warehouses)
            {
                result.Add(WarehouseMapper.ToDto(warehouse, _system.Stock));
            }

            return result;
        }
    }

    /// <summary>
    /// Magazyn o podanym kodzie
    /// </summary>
    public WarehouseDto GetWarehouse(string code)
    {
        lock (_lock)
        {
            return WarehouseMapper.ToDto(_system.GetWarehouse(code), _system.Stock);
        }
    }

    /// <summary>
    /// Dodaje magazyn
    /// </summary>
    public WarehouseDto AddWarehouse(CreateWarehouseRequest request)
    {
        lock (_lock)
        {
            var warehouse = _system.AddWarehouse(request.Code, request.Name);
            _repository.Save(_system);
            return WarehouseMapper.ToDto(warehouse, _system.Stock);
            
        }
    }
    
    /// <summary>
    /// Dodaje strefę do magazynu
    /// </summary>
    public ZoneDto AddZone(string warehouseCode, CreateZoneRequest request)
    {
        lock (_lock)
        {
            var zone = _system.GetWarehouse(warehouseCode).AddZone(request.Code, request.Name);
            _repository.Save(_system);
            return WarehouseMapper.ToDto(zone, _system.Stock);
        }
    }
    
    /// <summary>
    /// Dodaje lokalizację do strefy do magazynu
    /// </summary>
    public LocationDto AddLocation(string warehouseCode, string zoneCode, CreateLocationRequest request)
    {
        lock (_lock)
        {
            var zone = FindZone(_system.GetWarehouse(warehouseCode), zoneCode);
            var location = zone.AddLocation(request.Code, request.MaxLoadKg);
            _repository.Save(_system);
            return WarehouseMapper.ToDto(location, _system.Stock);
        }
    }
    
    /// <summary>
    /// Wszystkie dokumenty magazynowe
    /// </summary>
    /// <returns></returns>
    public List<DocumentDto> GetDocuments()
    {
        lock (_lock)
        {
            var result = new List<DocumentDto>();
            foreach (var document in _system.Documents)
            {
                result.Add(DocumentMapper.ToDto(document));
            }

            return result;
        }
    }

    /// <summary>
    /// Dokument o podanym identyfikatorze
    /// </summary>
    public DocumentDto GetDocument(Guid id)
    {
        lock (_lock)
        {
            return DocumentMapper.ToDto(_system.GetDocument(id));
        }
    }

    /// <summary>
    /// Tworzy roboczy dokument PZ
    /// </summary>
    public DocumentDto CreateReceipt(CreateDocumentRequest request)
    {
        lock (_lock)
        {
            var document = _system.CreateReceipt(request.Date, request.ContractorTaxId ?? string.Empty);
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }

    /// <summary>
    /// Tworzy roboczy dokument WZ
    /// </summary>
    public DocumentDto CreateIssue(CreateDocumentRequest request)
    {
        lock (_lock)
        {
            var document = _system.CreateIssue(request.Date, request.ContractorTaxId ?? string.Empty);
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }
    
    /// <summary>
    /// Tworzy roboczy dokument MM
    /// </summary>
    public DocumentDto CreateTransfer(CreateDocumentRequest request)
    {
        lock (_lock)
        {
            var document = _system.CreateTransfer(request.Date);
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }
    
    /// <summary>Dodaje linię do roboczego dokumentu</summary>
    public DocumentDto AddLine(Guid id, AddDocumentLineRequest request)
    {
        lock (_lock)
        {
            var document = _system.GetDocument(id);
            document.AddLine(CreateLine(document.Prefix, request));
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }

    /// <summary>Usuwa linię o podanym numerze (liczonym od zera) z roboczego dokumentu</summary>
    public DocumentDto RemoveLine(Guid id, int index)
    {
        lock (_lock)
        {
            var document = _system.GetDocument(id);
            document.RemoveLine(index);
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }

    /// <summary>Księguje dokument: zmienia stan magazynu i nadaje numer</summary>
    public DocumentDto PostDocument(Guid id)
    {
        lock (_lock)
        {
            var document = _system.PostDocument(id);
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }

    /// <summary>Anuluje roboczy dokument</summary>
    public DocumentDto CancelDocument(Guid id)
    {
        lock (_lock)
        {
            var document = _system.GetDocument(id);
            document.Cancel();
            _repository.Save(_system);
            return DocumentMapper.ToDto(document);
        }
    }
    
    /// <summary>Stan każdego towaru z katalogu (także zerowy)</summary>
    public List<StockSummaryDto> GetStock()
    {
        lock (_lock)
        {
            var result = new List<StockSummaryDto>();
            foreach (var product in _system.Products)
            {
                result.Add(StockMapper.ToSummaryDto(product, _system.Stock));
            }

            return result;
        }
    }

    /// <summary>Stan jednego towaru</summary>
    public StockSummaryDto GetProductStock(string sku)
    {
        lock (_lock)
        {
            var product = _system.GetProduct(sku);
            return StockMapper.ToSummaryDto(product, _system.Stock);
        }
    }

    /// <summary>
    /// Partie w magazynie, opcjonalnie tylko jednego towaru albo jednej lokalizacji
    /// </summary>
    public List<StockLotDto> GetLots(string? sku, string? locationCode)
    {
        lock (_lock)
        {
            var result = new List<StockLotDto>();
            foreach (var lot in _system.Stock.Lots)
            {
                if (LotMatches(lot, sku, locationCode))
                {
                    result.Add(StockMapper.ToLotDto(lot));
                }
            }

            return result;
        }
    }

    
    private static bool LotMatches(StockLot lot, string? sku, string? locationCode)
    {
        if (!string.IsNullOrWhiteSpace(sku)
            && !string.Equals(lot.Product.Sku, sku.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(locationCode)
            && !string.Equals(lot.Location.FullCode, locationCode.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private DocumentLine CreateLine(string prefix, AddDocumentLineRequest request)
    {
        var product = _system.GetProduct(request.Sku);
        var quantity = new Quantity(request.Quantity, product.Unit);

        if (prefix == "PZ")
        {
            var location = _system.GetLocation(request.LocationCode ?? string.Empty);
            return DocumentLine.ForReceipt(product, quantity, new Money(request.UnitPrice), location, request.ExpiryDate);
            
        }

        if (prefix == "WZ")
        {
            return DocumentLine.ForIssue(product, quantity);
        }

        if (prefix == "MM")
        {
            var source = _system.GetLocation(request.SourceLocationCode ?? string.Empty);
            var destination = _system.GetLocation(request.LocationCode ?? string.Empty);
            return DocumentLine.ForTransfer(product, quantity, source, destination);
        }

        throw new ArgumentException($"Do dokumentu {prefix} nie można ręcznie dodawać linii.");
    }
    
    
    private static Unit ParseUnit(string text)
    {
        // TryParse przyjmuje też liczby (np. "99"), dlatego dodatkowo IsDefined.
        if (Enum.TryParse(text, true, out Unit unit) && Enum.IsDefined(unit))
        {
            return unit;
        }

        throw new ArgumentException($"Nieznana jednostka: {text}.");
    }

    private static ValuationType ParseValuation(string text)
    {
        if (Enum.TryParse(text, true, out ValuationType valuation) && Enum.IsDefined(valuation))
        {
            return valuation;
        }

        throw new ArgumentException($"Nieznana metoda wyceny: {text}.");
    }

    
    private static ContractorType ParseContractorType(string text)
    {
        if (Enum.TryParse(text, true, out ContractorType type) && Enum.IsDefined(type))
        {
            return type;
        }

        throw new ArgumentException($"Nieznany typ kontrahenta: {text}.");
    }

    private static Zone FindZone(Warehouse warehouse, string zoneCode)
    {
        var normalized = zoneCode.Trim().ToUpperInvariant();

        foreach (var zone in warehouse.Zones)
        {
            if (zone.Code == normalized)
            {
                return zone;
            }
        }

        throw new EntityNotFoundException("Strefa", normalized);
    }
    private readonly IWarehouseRepository _repository;

    /// <summary>Wczytuje dane z pliku albo, przy pierwszym uruchomieniu, tworzy dane demonstracyjne</summary>
    public WarehouseService(IConfiguration configuration, IHostEnvironment environment)
    {
        var relativePath = configuration["Data:FilePath"] ?? "data/warehouse.json";
        var filePath = Path.Combine(environment.ContentRootPath, relativePath);

        _repository = new JsonWarehouseRepository(filePath);
        _system = _repository.Load() ?? DemoData.Create();
        _repository.Save(_system);
    }
}