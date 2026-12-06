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

    /// <summary>Wszystkie towary</summary>
    public List<ProductDto> GetProducts()
    {
        lock (_lock)
        {
            var result = new List<ProductDto>();
            foreach (var product in _system.Products)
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

            _system.AddProduct(product);
            return ProductMapper.ToDto(product);
        }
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
}