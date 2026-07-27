using System.Security.Claims;
using DocFlow.Application.DocDigital.Commands.EnviarDocDigital;
using DocFlow.Application.DocDigital.Commands.RefreshTracking;
using DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;
using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Application.DocDigital.Queries.GetDocDigitalBandeja;
using DocFlow.Application.DocDigital.Queries.GetDocDigitalPdf;
using DocFlow.Application.DocDigital.Queries.ListDocDigitalDocumentos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/docdigital")]
[Authorize]
public class DocDigitalController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocDigitalController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns the current DocDigital inbox from the external API.
    /// Requires OAuth2 authentication — handled by the service layer.
    /// </summary>
    [HttpGet("bandeja")]
    [ProducesResponseType(typeof(IReadOnlyList<DocDigitalBandejaItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
    public async Task<IActionResult> Bandeja(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDocDigitalBandejaQuery(), ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns a paginated list of registered DocDigital documents.
    /// Supports filtering by estado and date range.
    /// </summary>
    [HttpGet("documentos")]
    [ProducesResponseType(typeof(PaginatedDocDigitalResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListDocumentos(
        [FromQuery] string? estado = null,
        [FromQuery] string? fechaDesde = null,
        [FromQuery] string? fechaHasta = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        var query = new ListDocDigitalDocumentosQuery(
            Estado: estado,
            FechaDesde: fechaDesde is not null ? DateOnly.Parse(fechaDesde) : null,
            FechaHasta: fechaHasta is not null ? DateOnly.Parse(fechaHasta) : null,
            Pagina: pagina,
            TamanoPagina: tamanoPagina);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Registers a document from the DocDigital inbox into DocFlow.
    /// Creates a Documento (Formato=REC, estado=Pendiente) and a DocDigitalDocumento tracking entity.
    /// Returns 201 with the created tracking entity.
    /// Rejects duplicates by DocDigitalId (409).
    /// </summary>
    [HttpPost("registrar")]
    [ProducesResponseType(typeof(DocDigitalDocumentoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarDocDigitalRequest req,
        CancellationToken ct)
    {
        try
        {
            var creadoPor = GetCurrentUserId();
            var cmd = new RegistrarDocDigitalCommand(
                req.DocDigitalId,
                req.Cite,
                req.Remitente,
                req.Materia,
                creadoPor);

            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetPdf), new { id = result.DocumentoId }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Sends a signed document to the DocDigital platform.
    /// Verifies the document has a signature (422 if missing), checks it hasn't already been sent (409),
    /// uploads to DocDigital, and transitions the tracking state to Entregado.
    /// </summary>
    [HttpPost("enviar")]
    [ProducesResponseType(typeof(DocDigitalDocumentoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Enviar(
        [FromBody] EnviarDocDigitalRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new EnviarDocDigitalCommand(req.DocumentoId);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("requiere firma"))
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Downloads the official PDF from DocDigital for a registered document.
    /// Caches the result as an Adjunto on the Documento for subsequent requests.
    /// Returns 404 if the document is not registered in DocDigital.
    /// </summary>
    [HttpGet("documentos/{id:guid}/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPdf(Guid id, CancellationToken ct)
    {
        var stream = await _mediator.Send(new GetDocDigitalPdfQuery(id), ct);

        if (stream is null)
            return NotFound(new { mensaje = $"Documento {id} no encontrado en DocDigital." });

        return File(stream, "application/pdf", $"docdigital-{id}.pdf");
    }

    /// <summary>
    /// Force-refreshes the tracking status from the DocDigital API.
    /// Can target a single document or bulk-refresh all non-Archivado documents.
    /// Returns the number of documents whose estado was updated.
    /// </summary>
    [HttpPost("tracking/refresh")]
    [ProducesResponseType(typeof(RefreshTrackingResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshTracking(
        [FromBody] RefreshTrackingRequest? req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new RefreshTrackingCommand(req?.DocumentoId);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // ── Helpers ──

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return userIdStr is not null ? Guid.Parse(userIdStr) : Guid.Empty;
    }
}

// ── Request DTOs (controller-level) ──

public record RegistrarDocDigitalRequest(
    string DocDigitalId,
    string Cite,
    string Remitente,
    string Materia);

public record EnviarDocDigitalRequest(Guid DocumentoId);

public record RefreshTrackingRequest(Guid? DocumentoId = null);
