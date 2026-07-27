using System.Security.Claims;
using DocFlow.Application.RRHH.Commands.ActualizarJornada;
using DocFlow.Application.RRHH.Commands.CambiarEstadoJornada;
using DocFlow.Application.RRHH.Commands.CrearJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetJornada;
using DocFlow.Application.RRHH.Queries.ListJornadas;
using DocFlow.Domain.Enums.RRHH;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/jornadas")]
[Authorize(Roles = "RRHH,Jefatura,Administrador")]
public class JornadasController : ControllerBase
{
    private readonly IMediator _mediator;

    public JornadasController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a paginated list of Jornadas with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedJornadasResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? nombre = null,
        [FromQuery] bool? soloActivas = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new ListJornadasQuery(nombre, soloActivas, page, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns a Jornada by its ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JornadaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetJornadaQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Creates a new Jornada template.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(JornadaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Crear([FromBody] CrearJornadaRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new CrearJornadaCommand(req.Nombre, req.Descripcion, req.ToleranciaAtrasoMinutos, GetCurrentUserId());
            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Updates a Jornada's name, description, tolerancia, and bloques.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(JornadaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarJornadaRequest req, CancellationToken ct)
    {
        try
        {
            var bloques = req.Bloques.Select(b => new BloqueRequest(b.DiaSemana, b.HoraInicio, b.HoraFin, b.MinutosColacion)).ToList();
            var cmd = new ActualizarJornadaCommand(id, req.Nombre, req.Descripcion, req.ToleranciaAtrasoMinutos, bloques);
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
    /// Activates or deactivates a Jornada.
    /// </summary>
    [HttpPost("{id:guid}/estado")]
    [ProducesResponseType(typeof(JornadaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(Guid id, [FromBody] CambiarEstadoJornadaRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new CambiarEstadoJornadaCommand(id, req.Activa);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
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

public record CrearJornadaRequest(
    string Nombre,
    string? Descripcion,
    int ToleranciaAtrasoMinutos);

public record BloqueRequestBody(
    DiaSemana DiaSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    int MinutosColacion);

public record ActualizarJornadaRequest(
    string Nombre,
    string? Descripcion,
    int ToleranciaAtrasoMinutos,
    IReadOnlyList<BloqueRequestBody> Bloques);

public record CambiarEstadoJornadaRequest(bool Activa);
