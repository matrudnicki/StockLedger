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

    /// <summary>Lista towarów z wyszukiwaniem po SKU lub nazwie i filtrem kategorii</summary>
    [HttpGet]
    public ActionResult<List<ProductDto>> GetAll(string? search, string? category, bool includeInactive = true)
    {
        return _service.GetProducts(search, category, includeInactive);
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
    
    /// <summary>Zmienia nazwę, kategorię,  cenę i minimalny stan towaru</summary>
    [HttpPut("{sku}")]
    public ActionResult<ProductDto> Update(string sku, UpdateProductRequest request)
    {
        return _service.UpdateProduct(sku, request);
    }
    
    /// <summary>Wycofuje towar</summary>
    [HttpPost("{sku}/deactivate")]
    public ActionResult<ProductDto> Deactivate(string sku)
    {
        return _service.DeactivateProduct(sku);
    }

    
    /// <summary>Przywraca wycofany towar</summary>
    [HttpPost("{sku}/activate")]
    public ActionResult<ProductDto> Activate(string sku)
    {
        return _service.ActivateProduct(sku);
    }
    
    /// <summary>Usuwa towar bez historii ruchów</summary>
    [HttpDelete("{sku}")]
    public IActionResult Delete(string sku)
    {
        _service.RemoveProduct(sku);
        return NoContent();
    }
}