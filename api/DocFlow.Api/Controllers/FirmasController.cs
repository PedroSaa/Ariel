using System.Security.Claims;
using DocFlow.Application.Firmas.Commands.SolicitarFirma;
using DocFlow.Application.Firmas.Commands.ValidarFirma;
using DocFlow.Application.Firmas.DTOs;
using DocFlow.Application.Firmas.Queries.GetFirmaTicket;
using DocFlow.Application.Firmas.Queries.GetHistorialFirmas;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/firmas")]
[Authorize]
[HasPermission("firmas.ver")]
public class FirmasController : ControllerBase
{
    private readonly IMediator _mediator;

    public FirmasController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Creates a new electronic signature ticket for a document.
    /// Requires Administrador, MinistroFe, or Firmante role.
    /// Returns 409 if an active ticket already exists for the document.
    /// </summary>
    [HttpPost("tickets")]
    [Authorize(Roles = "Administrador,MinistroFe,Firmante,Jefatura")]
    [HasPermission("firmas.gestionar")]
    [ProducesResponseType(typeof(SolicitarFirmaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SolicitarFirma(
        [FromBody] SolicitarFirmaRequest req,
        CancellationToken ct)
    {
        try
        {
            var solicitadoPor = GetCurrentUserId();
            var cmd = new SolicitarFirmaCommand(req.DocumentoId, solicitadoPor);
            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetTicket), new { id = result.TicketId }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("activo"))
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns the detail of a FirmaTicket by ID.
    /// All authenticated users may access.
    /// </summary>
    [HttpGet("tickets/{id:guid}")]
    [ProducesResponseType(typeof(FirmaTicketDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTicket(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetFirmaTicketQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Validates an existing FirmaTicket via FirmaGob.
    /// Updates ticket estado and optionally calls Documento.Firmar() in one transaction.
    /// Requires Administrador, MinistroFe, or Firmante role.
    /// </summary>
    [HttpPost("tickets/{id:guid}/validate")]
    [Authorize(Roles = "Administrador,MinistroFe,Firmante,Jefatura")]
    [HasPermission("firmas.gestionar")]
    [ProducesResponseType(typeof(FirmaTicketDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidarFirma(Guid id, CancellationToken ct)
    {
        try
        {
            var validadoPor = GetCurrentUserId();
            var cmd = new ValidarFirmaCommand(id, validadoPor);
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
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns a paginated historial of FirmaTickets.
    /// Supports filtering by documentoId, estado, and solicitadoPor.
    /// All authenticated users may access.
    /// </summary>
    [HttpGet("historial")]
    [ProducesResponseType(typeof(PagedResult<FirmaTicketResumenDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistorial(
        [FromQuery] Guid? documentoId = null,
        [FromQuery] string? estado = null,
        [FromQuery] Guid? solicitadoPor = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoFirma? estadoFirma = null;
        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoFirma>(estado, true, out var parsed))
            estadoFirma = parsed;

        var query = new GetHistorialFirmasQuery(documentoId, estadoFirma, solicitadoPor, pageNumber, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    // ── Helpers ──

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return userIdStr is not null ? Guid.Parse(userIdStr) : Guid.Empty;
    }
}

// ── Request DTOs (controller-level) ──

public record SolicitarFirmaRequest(Guid DocumentoId);
