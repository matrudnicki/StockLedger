using Microsoft.AspNetCore.Mvc;
using StockLedger.Api.Services;
using StockLedger.Contracts;

namespace StockLedger.Api.Controllers;

/// <summary>
/// Dokumenty magazynowe: PZ, WZ, MM, PW i RW z inwentaryzacji
/// </summary>
[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly WarehouseService _service;

    /// <summary>
    /// Tworzy kontroler
    /// </summary>
    public DocumentsController(WarehouseService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista dokumentów
    /// </summary>
    [HttpGet]
    public ActionResult<List<DocumentDto>> GetAll()
    {
        return _service.GetDocuments();
    }

    /// <summary>
    /// Jeden dokument z liniami
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<DocumentDto> Get(Guid id)
    {
        return _service.GetDocument(id);
    }

    /// <summary>
    /// Nowy roboczy PZ
    /// </summary>
    [HttpPost("receipts")]
    public ActionResult<DocumentDto> CreateReceipt(CreateDocumentRequest request)
    {
        var created = _service.CreateReceipt(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
    
    /// <summary>
    /// Nowy roboczy WZ
    /// </summary>
    [HttpPost("issues")]
    public ActionResult<DocumentDto> CreateIssue(CreateDocumentRequest request)
    {
        var created = _service.CreateIssue(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
    
    /// <summary>
    /// Nowy roboczy MM
    /// </summary>
    [HttpPost("transfers")]
    public ActionResult<DocumentDto> CreateTransfer(CreateDocumentRequest request)
    {
        var created = _service.CreateTransfer(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>Dodaje linię do roboczego dokumentu</summary>
    [HttpPost("{id}/lines")]
    public ActionResult<DocumentDto> AddLine(Guid id, AddDocumentLineRequest request)
    {
        return _service.AddLine(id, request);
    }

    
    /// <summary>Usuwa linię o podanym numerze (liczonym od zera) z roboczego dokumentu</summary>
    [HttpDelete("{id}/lines/{index}")]
    public ActionResult<DocumentDto> RemoveLine(Guid id, int index)
    {
        return _service.RemoveLine(id, index);
    }

    /// <summary>Księguje dokument: zmienia stan magazynu i nadaje numer</summary>
    [HttpPost("{id}/post")]
    public ActionResult<DocumentDto> PostDocument(Guid id)
    {
        return _service.PostDocument(id);
    }
    

    /// <summary>Anuluje roboczy dokument</summary>
    [HttpPost("{id}/cancel")]
    public ActionResult<DocumentDto> CancelDocument(Guid id)
    {
        return _service.CancelDocument(id);
    }
    
}