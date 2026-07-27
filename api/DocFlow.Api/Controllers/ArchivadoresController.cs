using DocFlow.Application.Archivadores.Commands;
using DocFlow.Application.Archivadores.DTOs;
using DocFlow.Application.Archivadores.Queries.GetArchivador;
using DocFlow.Application.Archivadores.Queries.ListArchivadores;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/archivadores")]
[Authorize]
[HasPermission("archivadores.ver")]
public class ArchivadoresController : ControllerBase
{
    private readonly IMediator _mediator;

    public ArchivadoresController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    [HttpPost]
    [HasPermission("archivadores.gestionar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CrearArchivadorRequest req,
        CancellationToken ct)
    {
        var id = await _mediator.Send(new CrearArchivadorCommand(
            req.Anio, req.Mes, req.Caja, req.Descripcion), ct);
        return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedArchivadoresResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int? anio = null,
        [FromQuery] int? mes = null,
        [FromQuery] string? estado = null,
        [FromQuery] string? busqueda = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        var query = new ListArchivadoresQuery(anio, mes, estado, busqueda, pagina, tamanoPagina);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ArchiverDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetArchivadorQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [HasPermission("archivadores.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] ActualizarArchivadorRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarArchivadorCommand(id, req.Caja, req.Descripcion), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("archivadores.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new DeleteArchivadorCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/prestamo")]
    [HasPermission("archivadores.gestionar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegistrarPrestamo(
        Guid id, [FromBody] PrestamoRequest req, CancellationToken ct)
    {
        try
        {
            var prestamoId = await _mediator.Send(
                new RegistrarPrestamoCommand(id, UsuarioActualId, req.Observacion), ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, new { id = prestamoId });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/devolucion")]
    [HasPermission("archivadores.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegistrarDevolucion(Guid id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new RegistrarDevolucionCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}

public record CrearArchivadorRequest(
    int Anio,
    int Mes,
    string Caja,
    string? Descripcion = null);

public record ActualizarArchivadorRequest(
    string? Caja = null,
    string? Descripcion = null);

public record PrestamoRequest(string? Observacion = null);
