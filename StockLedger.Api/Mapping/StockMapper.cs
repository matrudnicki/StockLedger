using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Mapping;

/// <summary>Zamienia stan magazynu na DTO</summary>
public static class StockMapper
{
    /// <summary>Stan jednego towaru: łączna ilość i wartość ze wszystkich jego partii</summary>
    public static StockSummaryDto ToSummaryDto(Product product, Stock stock)
    {
        return new StockSummaryDto
        {
            Sku = product.Sku,
            ProductName = product.Name,
            Quantity = stock.GetQuantity(product).Value,
            Unit = product.Unit.ToString(),
            Value = stock.GetValue(product).Amount
        };
    }

    /// <summary>Jedna partia towaru</summary>
    public static StockLotDto ToLotDto(StockLot lot)
    {
        return new StockLotDto
        {
            Number = lot.Number,
            Sku = lot.Product.Sku,
            ProductName = lot.Product.Name,
            LocationCode = lot.Location.FullCode,
            Quantity = lot.RemainingQuantity.Value,
            Unit = lot.RemainingQuantity.Unit.ToString(),
            Value = lot.RemainingValue.Amount,
            ReceivedOn = lot.ReceivedOn,
            ExpiryDate = lot.ExpiryDate
        };
    }
}