using System.Security.Claims;
using DocFlow.Application.RRHH.Commands.AprobarHorasExtra;
using DocFlow.Application.RRHH.Commands.AprobarPermiso;
using DocFlow.Application.RRHH.Commands.CancelarHorasExtra;
using DocFlow.Application.RRHH.Commands.CancelarPermiso;
using DocFlow.Application.RRHH.Commands.CrearHorasExtra;
using DocFlow.Application.RRHH.Commands.CrearPermiso;
using DocFlow.Application.RRHH.Commands.EnviarHorasExtra;
using DocFlow.Application.RRHH.Commands.EnviarPermiso;
using DocFlow.Application.RRHH.Commands.RechazarHorasExtra;
using DocFlow.Application.RRHH.Commands.RechazarPermiso;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetHorasExtra;
using DocFlow.Application.RRHH.Queries.GetPermiso;
using DocFlow.Application.RRHH.Queries.ListHorasExtras;
using DocFlow.Application.RRHH.Queries.ListPermisos;
using DocFlow.Domain.Enums.RRHH;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/rrhh")]
[Authorize(Roles = "RRHH,Jefatura,Administrador")]
public class RRHHController : ControllerBase
{
    private readonly IMediator _mediator;

    public RRHHController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    // ─── Permisos ────────────────────────────────────────────────────────────

    [HttpGet("permisos")]
    [ProducesResponseType(typeof(PaginatedRrhhResponse<PermisoListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPermisos(
        [FromQuery] Guid? solicitanteId = null,
        [FromQuery] string? estado = null,
        [FromQuery] DateOnly? fechaDesde = null,
        [FromQuery] DateOnly? fechaHasta = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoSolicitudRrhh? estadoEnum = estado is not null && Enum.TryParse<EstadoSolicitudRrhh>(estado, true, out var e) ? e : null;

        var result = await _mediator.Send(
            new ListPermisosQuery(solicitanteId, estadoEnum, fechaDesde, fechaHasta, page, pageSize), ct);

        return Ok(result);
    }

    [HttpGet("permisos/{id:guid}")]
    [ProducesResponseType(typeof(PermisoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPermiso(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetPermisoQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("permisos")]
    [ProducesResponseType(typeof(PermisoCreado), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CrearPermiso([FromBody] CrearPermisoRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CrearPermisoCommand(
            req.SolicitanteId,
            req.Tipo,
            req.Motivo,
            req.FechaInicio,
            req.FechaFin,
            UsuarioActualId,
            req.EsJornadaCompleta,
            req.HoraInicio,
            req.HoraFin,
            req.Descripcion), ct);

        return CreatedAtAction(nameof(GetPermiso), new { id = result.Id }, result);
    }

    [HttpPost("permisos/{id:guid}/enviar")]
    [ProducesResponseType(typeof(PermisoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EnviarPermiso(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new EnviarPermisoCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("permisos/{id:guid}/aprobar")]
    [Authorize(Roles = "RRHH,Jefatura,Administrador")]
    [ProducesResponseType(typeof(PermisoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AprobarPermiso(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new AprobarPermisoCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("permisos/{id:guid}/rechazar")]
    [Authorize(Roles = "RRHH,Jefatura,Administrador")]
    [ProducesResponseType(typeof(PermisoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RechazarPermiso(Guid id, [FromBody] RechazarRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new RechazarPermisoCommand(id, UsuarioActualId, req.Motivo), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("permisos/{id:guid}/cancelar")]
    [ProducesResponseType(typeof(PermisoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelarPermiso(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CancelarPermisoCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    // ─── Horas Extras ────────────────────────────────────────────────────────

    [HttpGet("horas-extras")]
    [ProducesResponseType(typeof(PaginatedRrhhResponse<HorasExtraListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListHorasExtras(
        [FromQuery] Guid? funcionarioId = null,
        [FromQuery] string? estado = null,
        [FromQuery] DateOnly? fechaDesde = null,
        [FromQuery] DateOnly? fechaHasta = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoSolicitudRrhh? estadoEnum = estado is not null && Enum.TryParse<EstadoSolicitudRrhh>(estado, true, out var e) ? e : null;

        var result = await _mediator.Send(
            new ListHorasExtrasQuery(funcionarioId, estadoEnum, fechaDesde, fechaHasta, page, pageSize), ct);

        return Ok(result);
    }

    [HttpGet("horas-extras/{id:guid}")]
    [ProducesResponseType(typeof(HorasExtraDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHorasExtra(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetHorasExtraQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("horas-extras")]
    [ProducesResponseType(typeof(HorasExtraCreada), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CrearHorasExtra([FromBody] CrearHorasExtraRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CrearHorasExtraCommand(
            req.FuncionarioId,
            req.Fecha,
            req.HoraInicio,
            req.HoraFin,
            req.Motivo,
            UsuarioActualId,
            req.Descripcion), ct);

        return CreatedAtAction(nameof(GetHorasExtra), new { id = result.Id }, result);
    }

    [HttpPost("horas-extras/{id:guid}/enviar")]
    [ProducesResponseType(typeof(HorasExtraDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EnviarHorasExtra(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new EnviarHorasExtraCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("horas-extras/{id:guid}/aprobar")]
    [Authorize(Roles = "RRHH,Jefatura,Administrador")]
    [ProducesResponseType(typeof(HorasExtraDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AprobarHorasExtra(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new AprobarHorasExtraCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("horas-extras/{id:guid}/rechazar")]
    [Authorize(Roles = "RRHH,Jefatura,Administrador")]
    [ProducesResponseType(typeof(HorasExtraDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RechazarHorasExtra(Guid id, [FromBody] RechazarRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new RechazarHorasExtraCommand(id, UsuarioActualId, req.Motivo), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("horas-extras/{id:guid}/cancelar")]
    [ProducesResponseType(typeof(HorasExtraDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelarHorasExtra(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CancelarHorasExtraCommand(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}

// ─── Request Models ──────────────────────────────────────────────────────────

public record CrearPermisoRequest(
    Guid SolicitanteId,
    TipoPermiso Tipo,
    string Motivo,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    bool EsJornadaCompleta = true,
    TimeOnly? HoraInicio = null,
    TimeOnly? HoraFin = null,
    string? Descripcion = null);

public record CrearHorasExtraRequest(
    Guid FuncionarioId,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    string Motivo,
    string? Descripcion = null);

public record RechazarRequest(string Motivo);
