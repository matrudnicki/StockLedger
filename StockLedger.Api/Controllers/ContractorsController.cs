using Microsoft.AspNetCore.Mvc;
using StockLedger.Api.Services;
using StockLedger.Contracts;

namespace StockLedger.Api.Controllers;

/// <summary>Kontrahenci: dostawcy i odbiorcy</summary>
[ApiController]
[Route("api/contractors")]
public class ContractorsController : ControllerBase
{
    private readonly WarehouseService _service;

    /// <summary>Tworzy kontroler</summary>
    public ContractorsController(WarehouseService service)
    {
        _service = service;
    }

    /// <summary>Lista kontrahentow</summary>
    [HttpGet]
    public ActionResult<List<ContractorDto>> GetAll()
    {
        return _service.GetContractors();
    }

    /// <summary>Jeden kontrahent po NIP</summary>
    [HttpGet("{taxId}")]
    public ActionResult<ContractorDto> Get(string taxId)
    {
        return _service.GetContractor(taxId);
    }

    /// <summary>Nowy kontrahent</summary>
    [HttpPost]
    public ActionResult<ContractorDto> Create(CreateContractorRequest request)
    {
        var created = _service.AddContractor(request);
        return CreatedAtAction(nameof(Get), new { taxId = created.TaxId }, created);
    }
}