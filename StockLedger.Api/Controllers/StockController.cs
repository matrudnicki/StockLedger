using Microsoft.AspNetCore.Mvc;
using StockLedger.Api.Services;
using StockLedger.Contracts;

namespace StockLedger.Api.Controllers;

/// <summary>Stany magazynowe: ilość i wartość towarów oraz partie</summary>
[ApiController]
[Route("api/stock")]
public class StockController : ControllerBase
{
    private readonly WarehouseService _service;

    /// <summary>Tworzy kontroler </summary>
    public StockController(WarehouseService service)
    {
        _service = service;
    }

    /// <summary>Stan każdego towaru</summary>
    [HttpGet]
    public ActionResult<List<StockSummaryDto>> GetAll()
    {
        return _service.GetStock();
    }

    
    /// <summary>
    ///Partie, opcjonalnie tylko jednego towaru albo jednej lokalizacji
    /// </summary>
    [HttpGet("lots")]
    public ActionResult<List<StockLotDto>> GetLots(string? sku, string? locationCode)
    {
        return _service.GetLots(sku, locationCode);
    }

    /// <summary>Stan jednego towaru</summary>
    [HttpGet("{sku}")]
    public ActionResult<StockSummaryDto> Get(string sku)
    {
        return _service.GetProductStock(sku);
    }
}