using Microsoft.AspNetCore.Mvc;
using StockLedger.Api.Services;
using StockLedger.Contracts;

namespace StockLedger.Api.Controllers;

/// <summary>
/// Magazyny, strefy i lokalizacje
/// </summary>
[ApiController]
[Route("api/warehouses")]
public class WarehousesController : ControllerBase
{
    private readonly WarehouseService _service;

    /// <summary>
    /// Tworzy kontroler (serwis wstrzykuje ASP.NET)
    /// </summary>
    public WarehousesController(WarehouseService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista magazynów ze strefami, lokalizacjami i zajętością
    /// </summary>
    [HttpGet]
    public ActionResult<List<WarehouseDto>> GetAll()
    {
        return _service.GetWarehouses();
    }

    /// <summary>
    /// Jeden magazyn
    /// </summary>
    [HttpGet("{code}")]
    public ActionResult<WarehouseDto> Get(string code)
    {
        return _service.GetWarehouse(code);
    }

    /// <summary>
    /// Nowy magazyn
    /// </summary>
    [HttpPost]
    public ActionResult<WarehouseDto> Create(CreateWarehouseRequest request)
    {
        var created = _service.AddWarehouse(request);
        return CreatedAtAction(nameof(Get), new { code = created.Code }, created);
    }

    /// <summary>
    /// Nowa strefa w magazynie
    /// </summary>
    [HttpPost("{code}/zones")]
    public ActionResult<ZoneDto> AddZone(string code, CreateZoneRequest request)
    {
        var created = _service.AddZone(code, request);
        return CreatedAtAction(nameof(Get), new { code }, created);
    }
    
    /// <summary>
    /// Nowa lokalizacja w strefie magazynu
    /// </summary>
    [HttpPost("{code}/zones/{zoneCode}/locations")]
    public ActionResult<LocationDto> AddLocation(string code, string zoneCode, CreateLocationRequest request)
    {
        var created = _service.AddLocation(code, zoneCode, request);
        return CreatedAtAction(nameof(Get), new { code }, created);
    }
}