using System.Security.Claims;
using DocFlow.Application.Oirs.Commands.CerrarOirs;
using DocFlow.Application.Oirs.Commands.DerivarInternoOirs;
using DocFlow.Application.Oirs.Commands.DerivarOirs;
using DocFlow.Application.Oirs.Commands.ResponderOirs;
using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Queries.GetOirs;
using DocFlow.Application.Oirs.Queries.GetOirsOficinaBandeja;
using DocFlow.Application.Oirs.Queries.GetOirsTrazabilidad;
using DocFlow.Application.Oirs.Queries.ListOirs;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/oirs")]
[Authorize]
[HasPermission("oirs.ver")]
public class OirsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OirsController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a paginated list of OIRS solicitudes with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedOirsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? busqueda = null,
        [FromQuery] string? estado = null,
        [FromQuery] DateOnly? fechaDesde = null,
        [FromQuery] DateOnly? fechaHasta = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoOIRS? estadoOirs = null;
        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoOIRS>(estado, true, out var parsed))
            estadoOirs = parsed;

        var query = new ListOirsQuery(
            Busqueda: busqueda,
            Estado: estadoOirs,
            FechaDesde: fechaDesde,
            FechaHasta: fechaHasta,
            Page: page,
            PageSize: pageSize);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns OIRS solicitude detail with historial and respuestas.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OirsDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetOirsQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns the office bandeja (OIRS filtered by office/unit).
    /// </summary>
    [HttpGet("oficina/bandeja")]
    [ProducesResponseType(typeof(PaginatedOirsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> OficinaBandeja(
        [FromQuery] string? busqueda = null,
        [FromQuery] string? estado = null,
        [FromQuery] Guid? unidadDestinoId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoOIRS? estadoOirs = null;
        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoOIRS>(estado, true, out var parsed))
            estadoOirs = parsed;

        var query = new GetOirsOficinaBandejaQuery(
            Busqueda: busqueda,
            Estado: estadoOirs,
            UnidadDestinoId: unidadDestinoId,
            Page: page,
            PageSize: pageSize);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Derives an OIRS solicitude to another unit.
    /// </summary>
    [HttpPost("{id:guid}/derivar")]
    [HasPermission("oirs.gestionar")]
    [ProducesResponseType(typeof(OirsDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Derivar(Guid id, [FromBody] DerivarOirsRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new DerivarOirsCommand(id, GetCurrentUserId(), req.UnidadDestino, req.Observacion);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Re-derives an OIRS solicitude internally within the virtual office.
    /// </summary>
    [HttpPost("{id:guid}/derivar-interno")]
    [HasPermission("oirs.gestionar")]
    [ProducesResponseType(typeof(OirsDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DerivarInterno(Guid id, [FromBody] DerivarOirsRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new DerivarInternoOirsCommand(id, GetCurrentUserId(), req.UnidadDestino, req.Observacion);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns the traceability (history) entries of an OIRS solicitude.
    /// </summary>
    [HttpGet("{id:guid}/trazabilidad")]
    [ProducesResponseType(typeof(IReadOnlyList<OirsHistorialEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Trazabilidad(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetOirsTrazabilidadQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Responds to an OIRS solicitude.
    /// </summary>
    [HttpPost("{id:guid}/responder")]
    [HasPermission("oirs.gestionar")]
    [ProducesResponseType(typeof(OirsDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Responder(Guid id, [FromBody] ResponderOirsRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new ResponderOirsCommand(id, GetCurrentUserId(), req.RespuestaOficial, req.ReferenciaDocumento);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Closes an OIRS solicitude.
    /// </summary>
    [HttpPost("{id:guid}/cerrar")]
    [HasPermission("oirs.gestionar")]
    [ProducesResponseType(typeof(OirsDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cerrar(Guid id, CancellationToken ct)
    {
        try
        {
            var cmd = new CerrarOirsCommand(id, GetCurrentUserId());
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    // ── Helpers ──

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null
            ? Guid.Parse(userId)
            : throw new UnauthorizedAccessException("Token inválido.");
    }
}

// ── Request DTOs (controller-level) ──

public record DerivarOirsRequest(string UnidadDestino, string? Observacion);
public record ResponderOirsRequest(string RespuestaOficial, string? ReferenciaDocumento);
