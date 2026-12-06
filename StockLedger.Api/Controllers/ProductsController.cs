using Microsoft.AspNetCore.Mvc;
using StockLedger.Api.Services;
using StockLedger.Contracts;

namespace StockLedger.Api.Controllers;

/// <summary>Katalog towarów</summary>
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly WarehouseService _service;

    /// <summary>Tworzy kontroler (serwis wstrzykuje ASP.NET)</summary>
    public ProductsController(WarehouseService service)
    {
        _service = service;
    }

    /// <summary>Lista towarów</summary>
    [HttpGet]
    public ActionResult<List<ProductDto>> GetAll()
    {
        return _service.GetProducts();
    }

    /// <summary>Jeden towar</summary>
    [HttpGet("{sku}")]
    public ActionResult<ProductDto> Get(string sku)
    {
        return _service.GetProduct(sku);
    }

    /// <summary>Nowy towar</summary>
    [HttpPost]
    public ActionResult<ProductDto> Create(CreateProductRequest request)
    {
        var created = _service.AddProduct(request);
        return CreatedAtAction(nameof(Get), new { sku = created.Sku }, created);
    }
}