using DocFlow.Application.Documentos.DTOs;
using DocFlow.Application.Documentos.Commands.ActualizarTareaDocumento;
using DocFlow.Application.Documentos.Commands.AnularTareaDocumento;
using DocFlow.Application.Documentos.Commands.CompletarTareaDocumento;
using DocFlow.Application.Documentos.Commands.CrearTareaDocumento;
using DocFlow.Application.Documentos.Commands.ResponderTareaDocumento;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Documentos.Queries.GetDocumentoDetalle;
using DocFlow.Application.Documentos.Queries.SearchDocumentos;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/documentos")]
[Authorize]
[HasPermission("documentos.ver")]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IExcelExportService _excelExport;
    private readonly IPdfExportService _pdfExport;

    public DocumentsController(
        IMediator mediator,
        IExcelExportService excelExport,
        IPdfExportService pdfExport)
    {
        _mediator = mediator;
        _excelExport = excelExport;
        _pdfExport = pdfExport;
    }

    // MUST be before {id:guid} to avoid "export" being captured as a GUID
    [HttpGet("export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Export(
        [FromQuery] string format,
        [FromQuery] string? remitente = null,
        [FromQuery] string? destinatario = null,
        [FromQuery] string? estado = null,
        [FromQuery] Guid? departamentoId = null,
        [FromQuery] string? fechaDesde = null,
        [FromQuery] string? fechaHasta = null,
        [FromQuery] string? formato = null,
        [FromQuery] string? materia = null,
        [FromQuery] string? numero = null,
        [FromQuery] int? correlativo = null,
        [FromQuery] string? sortColumn = null,
        [FromQuery] string? sortDirection = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(format))
            return BadRequest(new { mensaje = "El par\u00E1metro 'format' es obligatorio (xlsx | pdf)." });

        var normalizedFormat = format.Trim().ToLowerInvariant();
        if (normalizedFormat is not ("xlsx" or "pdf"))
            return BadRequest(new { mensaje = "Formato no v\u00E1lido. Use 'xlsx' o 'pdf'." });

        // Search all matching documents (unpaginated)
        var query = new SearchDocumentsQuery(
            remitente, destinatario, estado, departamentoId,
            fechaDesde is not null ? DateOnly.Parse(fechaDesde) : null,
            fechaHasta is not null ? DateOnly.Parse(fechaHasta) : null,
            formato, materia, numero, correlativo,
            sortColumn, sortDirection,
            Pagina: 1, TamanoPagina: int.MaxValue);

        var searchResult = await _mediator.Send(query, ct);

        var exportItems = searchResult.Items
            .Select(d => new ExportItem(
                d.Correlativo,
                d.Numero,
                d.Fecha,
                d.Formato,
                d.Remitente,
                d.Destinatario,
                d.Estado,
                d.Prioridad,
                d.Materia))
            .ToList();

        var filterSummary = BuildFilterSummary(remitente, destinatario, estado, departamentoId,
            fechaDesde, fechaHasta, formato, materia, numero, correlativo);

        if (normalizedFormat == "xlsx")
        {
            var bytes = _excelExport.Export(exportItems);
            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "documentos.xlsx");
        }
        else
        {
            var metadata = new ExportMetadata
            {
                Title = "Consulta de Documentos",
                GeneratedAt = DateTime.UtcNow,
                FilterSummary = filterSummary,
                TotalItems = searchResult.TotalItems,
            };
            var bytes = _pdfExport.Export(exportItems, metadata);
            return File(bytes, "application/pdf", "documentos.pdf");
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<DocumentoSearchItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] string? remitente = null,
        [FromQuery] string? destinatario = null,
        [FromQuery] string? estado = null,
        [FromQuery] Guid? departamentoId = null,
        [FromQuery] string? fechaDesde = null,
        [FromQuery] string? fechaHasta = null,
        [FromQuery] string? formato = null,
        [FromQuery] string? materia = null,
        [FromQuery] string? numero = null,
        [FromQuery] int? correlativo = null,
        [FromQuery] string? sortColumn = null,
        [FromQuery] string? sortDirection = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 50,
        CancellationToken ct = default)
    {
        var query = new SearchDocumentsQuery(
            remitente, destinatario, estado, departamentoId,
            fechaDesde is not null ? DateOnly.Parse(fechaDesde) : null,
            fechaHasta is not null ? DateOnly.Parse(fechaHasta) : null,
            formato, materia, numero, correlativo,
            sortColumn, sortDirection,
            pagina, tamanoPagina);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocFlow.Application.Bandeja.DTOs.DocumentoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetDocumentoDetalleQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/tareas")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CrearTarea(Guid id, [FromBody] CrearTareaRequest req, CancellationToken ct)
    {
        try
        {
            var tareaId = await _mediator.Send(new CrearTareaDocumentoCommand(
                id,
                GetCurrentUserId(),
                req.Descripcion,
                req.AsignadoAId,
                req.Observacion,
                req.FechaRespuesta,
                req.FechaCumplimiento), ct);

            return CreatedAtAction(nameof(GetDetalle), new { id }, new { id = tareaId });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (DbUpdateException ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                mensaje = "No se pudo guardar la tarea.",
                detalle = ex.GetBaseException().Message,
            });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                mensaje = "Error inesperado al crear la tarea.",
                detalle = ex.Message,
            });
        }
    }

    [HttpPut("{id:guid}/tareas/{tareaId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ActualizarTarea(Guid id, Guid tareaId, [FromBody] CrearTareaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarTareaDocumentoCommand(
                id,
                tareaId,
                GetCurrentUserId(),
                req.Descripcion,
                req.AsignadoAId,
                req.Observacion,
                req.FechaRespuesta,
                req.FechaCumplimiento), ct);

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "La tarea fue modificada o ya no existe." });
        }
    }

    [HttpPut("{id:guid}/tareas/{tareaId:guid}/responder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ResponderTarea(Guid id, Guid tareaId, [FromBody] ResponderTareaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ResponderTareaDocumentoCommand(
                id,
                tareaId,
                GetCurrentUserId(),
                req.Respuesta,
                req.Completar), ct);

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "La tarea fue modificada o ya no existe." });
        }
    }

    [HttpPut("{id:guid}/tareas/{tareaId:guid}/completar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CompletarTarea(Guid id, Guid tareaId, [FromBody] CompletarTareaRequest? req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new CompletarTareaDocumentoCommand(
                id,
                tareaId,
                GetCurrentUserId(),
                req?.FechaCumplimiento), ct);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}/tareas/{tareaId:guid}/anular")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AnularTarea(Guid id, Guid tareaId, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new AnularTareaDocumentoCommand(
                id,
                tareaId,
                GetCurrentUserId()), ct);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    private static string BuildFilterSummary(
        string? remitente, string? destinatario, string? estado, Guid? departamentoId,
        string? fechaDesde, string? fechaHasta, string? formato, string? materia,
        string? numero, int? correlativo)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(remitente)) parts.Add($"Remitente: {remitente}");
        if (!string.IsNullOrWhiteSpace(destinatario)) parts.Add($"Destinatario: {destinatario}");
        if (!string.IsNullOrWhiteSpace(estado)) parts.Add($"Estado: {estado}");
        if (departamentoId.HasValue) parts.Add($"Departamento: {departamentoId}");
        if (!string.IsNullOrWhiteSpace(fechaDesde)) parts.Add($"Desde: {fechaDesde}");
        if (!string.IsNullOrWhiteSpace(fechaHasta)) parts.Add($"Hasta: {fechaHasta}");
        if (!string.IsNullOrWhiteSpace(formato)) parts.Add($"Formato: {formato}");
        if (!string.IsNullOrWhiteSpace(materia)) parts.Add($"Materia: {materia}");
        if (!string.IsNullOrWhiteSpace(numero)) parts.Add($"N\u00FAmero: {numero}");
        if (correlativo.HasValue) parts.Add($"Correlativo: {correlativo}");

        return parts.Count > 0
            ? "Filtros: " + string.Join(" | ", parts)
            : "Sin filtros aplicados";
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var parsed))
            return parsed;

        throw new UnauthorizedAccessException("Token inválido.");
    }
}

public record CrearTareaRequest(
    string Descripcion,
    Guid? AsignadoAId,
    string? Observacion,
    DateTime? FechaRespuesta,
    DateTime? FechaCumplimiento);

public record ResponderTareaRequest(
    string Respuesta,
    bool Completar = false);

public record CompletarTareaRequest(DateTime? FechaCumplimiento);
