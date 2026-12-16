using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Mapping;

/// <summary>Zamienia towar z modelu na DTO</summary>
public static class ProductMapper
{
    /// <summary>Tworzy DTO towaru</summary>
    public static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            Sku = product.Sku,
            Name = product.Name,
            Category = product.Category,
            Unit = product.Unit.ToString(),
            UnitWeightKg = product.UnitWeightKg,
            ListPrice = product.ListPrice.Amount,
            MinStock = product.MinStock,
            TracksExpiry = product.TracksExpiry,
            Valuation = product.Valuation.ToString(),
            IsActive = product.IsActive
        };
    }
}