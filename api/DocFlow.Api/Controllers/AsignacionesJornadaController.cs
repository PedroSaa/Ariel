using System.Security.Claims;
using DocFlow.Application.RRHH.Commands.AsignarJornada;
using DocFlow.Application.RRHH.Commands.EliminarAsignacionJornada;
using DocFlow.Application.RRHH.Commands.FinalizarAsignacionJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetAsignacionJornada;
using DocFlow.Application.RRHH.Queries.GetAsignacionesJornada;
using DocFlow.Domain.Enums.RRHH;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/jornadas/asignaciones")]
[Authorize(Roles = "RRHH,Jefatura,Administrador")]
public class AsignacionesJornadaController : ControllerBase
{
    private readonly IMediator _mediator;

    public AsignacionesJornadaController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a paginated list of jornada assignments with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedAsignacionesJornadaResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] NivelAsignacionJornada? nivel = null,
        [FromQuery] Guid? destinoId = null,
        [FromQuery] Guid? jornadaId = null,
        [FromQuery] bool? soloVigentes = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetAsignacionesJornadaQuery(nivel, destinoId, jornadaId, soloVigentes, page, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns a single jornada assignment by its ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AsignacionJornadaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetAsignacionJornadaQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Creates a new jornada assignment.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AsignacionJornadaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Asignar([FromBody] AsignarJornadaRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new AsignarJornadaCommand(
                req.JornadaId, req.Nivel, req.DestinoId,
                req.FechaDesde, req.FechaHasta,
                GetCurrentUserId());
            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Closes an assignment by setting its FechaHasta.
    /// </summary>
    [HttpPost("{id:guid}/finalizar")]
    [ProducesResponseType(typeof(AsignacionJornadaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Finalizar(Guid id, [FromBody] FinalizarAsignacionRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new FinalizarAsignacionJornadaCommand(id, req.FechaHasta);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Deletes an assignment (use for corrections; prefer Finalizar for intentional closures).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarAsignacionJornadaCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null
            ? Guid.Parse(userId)
            : throw new UnauthorizedAccessException("Token inválido.");
    }
}

// ── Request DTOs (controller-level) ──────────────────────────────────────────

public record AsignarJornadaRequest(
    Guid JornadaId,
    NivelAsignacionJornada Nivel,
    Guid DestinoId,
    DateOnly FechaDesde,
    DateOnly? FechaHasta);

public record FinalizarAsignacionRequest(DateOnly FechaHasta);
