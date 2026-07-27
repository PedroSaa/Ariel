using System.Security.Claims;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetResumenEquipoJornada;
using DocFlow.Application.RRHH.Queries.GetResumenJornadaDiaria;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

/// <summary>
/// Read-only compliance endpoints. Computes on the fly from existing Marcaje records
/// crossed against the applicable Jornada for each funcionario/day.
/// </summary>
[ApiController]
[Route("api/jornadas/cumplimiento")]
[Authorize]
public class JornadaCumplimientoController : ControllerBase
{
    private readonly IMediator _mediator;

    public JornadaCumplimientoController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns the authenticated employee's own daily compliance summary for a date range.
    /// Any authenticated user can query their own data.
    /// </summary>
    [HttpGet("mi-resumen")]
    [ProducesResponseType(typeof(IReadOnlyList<ResumenJornadaDiaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MiResumen(
        [FromQuery] DateOnly fechaDesde,
        [FromQuery] DateOnly fechaHasta,
        CancellationToken ct)
    {
        try
        {
            var empleadoId = GetCurrentUserId();
            var query = new GetResumenJornadaDiariaQuery(empleadoId, fechaDesde, fechaHasta);
            var result = await _mediator.Send(query, ct);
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
    /// Returns a paginated team compliance rollup for a department on a given date.
    /// Requires the rrhh.jornadas.gestionar permission.
    /// </summary>
    [HttpGet("equipo")]
    [Authorize(Roles = "RRHH,Jefatura,Administrador")]
    [ProducesResponseType(typeof(PaginatedResumenEquipoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Equipo(
        [FromQuery] Guid departamentoId,
        [FromQuery] DateOnly fecha,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        try
        {
            var query = new GetResumenEquipoJornadaQuery(departamentoId, fecha, page, pageSize);
            var result = await _mediator.Send(query, ct);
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

    // ── Helpers ────────────────────────────────────────────────────────────────

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null
            ? Guid.Parse(userId)
            : throw new UnauthorizedAccessException("Token inválido.");
    }
}
