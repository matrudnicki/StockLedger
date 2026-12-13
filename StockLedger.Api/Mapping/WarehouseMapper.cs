using StockLedger.Contracts;
using StockLedger.Core;

namespace StockLedger.Api.Mapping;

/// <summary>
/// Zamienia magazyn, strefy i lokalizacje na DTO
/// </summary>
public static class WarehouseMapper
{
    /// <summary>
    /// Tworzy DTO magazynu razem ze strefami i lokalizacjami
    /// </summary>
    /// <param name="warehouse">Magazyn z modelu</param>
    /// <param name="stock">Stan magazynu, potrzebny do policzenia obciążenia lokalizacji</param>
    public static WarehouseDto ToDto(Warehouse warehouse, Stock stock)
    {
        var dto = new WarehouseDto
        {
            Code = warehouse.Code,
            Name = warehouse.Name
        };

        foreach (var zone in warehouse.Zones)
        {
            dto.Zones.Add(ToDto(zone, stock));
        }

        return dto;
    }

    /// <summary>
    /// Tworzy DTO strefy razem z lokalizacjami
    /// </summary>
    public static ZoneDto ToDto(Zone zone, Stock stock)
    {
        var dto = new ZoneDto()
        {
            Code = zone.Code,
            Name = zone.Name
        };

        foreach (var location in zone.Locations)
        {
            dto.Locations.Add(ToDto(location, stock));
        }

        return dto;
    }


    /// <summary>
    /// Tworzy DTO lokalizacji z obciążeniem i zajętością w procentach
    /// </summary>
    public static LocationDto ToDto(Location location, Stock stock)
    {
        var loadKg = stock.GetLoadKg(location);

        return new LocationDto
        {
            Code = location.Code,
            FullCode = location.FullCode,
            MaxLoadKg = location.MaxLoadKg,
            LoadKg = loadKg,
            OccupancyPercent = Math.Round(loadKg / location.MaxLoadKg * 100, 1)
        };
    }
}