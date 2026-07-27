using DocFlow.Application.Expedientes.Commands;
using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Application.Expedientes.Queries.GetExpediente;
using DocFlow.Application.Expedientes.Queries.GetExpedienteBitacora;
using DocFlow.Application.Expedientes.Queries.GetExpedienteHistorial;
using DocFlow.Application.Expedientes.Queries.GetExpedienteTree;
using DocFlow.Application.Expedientes.Queries.ListExpedientes;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/expedientes")]
[Authorize]
[HasPermission("expedientes.ver")]
public class ExpedientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpedientesController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    [HttpPost]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CrearExpedienteRequest req,
        CancellationToken ct)
    {
        var cmd = new CrearExpedienteCommand(
            req.NumeroExpediente,
            req.Titulo,
            UsuarioActualId,
            req.Descripcion,
            req.TipoExpediente,
            req.DepartamentoId,
            req.ResponsableId);

        var id = await _mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedExpedientesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? busqueda = null,
        [FromQuery] string? estado = null,
        [FromQuery] string? tipo = null,
        [FromQuery] Guid? departamentoId = null,
        [FromQuery] Guid? responsableId = null,
        [FromQuery] DateTime? fechaDesde = null,
        [FromQuery] DateTime? fechaHasta = null,
        [FromQuery] string? sortColumn = null,
        [FromQuery] string? sortDirection = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        var query = new ListExpedientesQuery(
            busqueda, estado, tipo, departamentoId, responsableId,
            fechaDesde, fechaHasta, sortColumn, sortDirection,
            pagina, tamanoPagina);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ExpedienteDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetExpedienteQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] ActualizarExpedienteRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarExpedienteCommand(
                id,
                UsuarioActualId,
                req.Titulo,
                req.Descripcion,
                req.TipoExpediente,
                req.DepartamentoId,
                req.ResponsableId,
                req.AccionEstado), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/documentos")]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddDocumento(Guid id, [FromBody] ExpedienteDocumentoRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new AgregarDocumentoCommand(id, req.DocumentoId, UsuarioActualId), ct);
            return NoContent();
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

    [HttpDelete("{id:guid}/documentos/{docId:guid}")]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveDocumento(Guid id, Guid docId, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new RemoverDocumentoCommand(id, docId, UsuarioActualId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:guid}/hitos")]
    [ProducesResponseType(typeof(IReadOnlyList<HitoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHitos(Guid id, CancellationToken ct)
    {
        try
        {
            // Reuse the detail query which includes hitos
            var result = await _mediator.Send(new GetExpedienteQuery(id), ct);
            return Ok(result.Hitos);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/hitos")]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateHito(Guid id, [FromBody] CrearHitoRequest req, CancellationToken ct)
    {
        try
        {
            var hitoId = await _mediator.Send(new CrearHitoCommand(
                id,
                req.Titulo,
                req.Tipo,
                req.Orden,
                UsuarioActualId,
                req.Descripcion,
                req.Fecha,
                req.ParentHitoId), ct);
            return CreatedAtAction(nameof(GetHitos), new { id }, new { id = hitoId });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}/hitos/{hitoId:guid}")]
    [HasPermission("expedientes.gestionar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateHito(
        Guid id, Guid hitoId, [FromBody] ActualizarHitoRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarHitoCommand(
                hitoId, id, UsuarioActualId,
                req.Titulo, req.Descripcion, req.Orden,
                req.Completado, req.ParentHitoId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:guid}/tree")]
    [ProducesResponseType(typeof(IReadOnlyList<TreeNodeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTree(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetExpedienteTreeQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:guid}/bitacora")]
    [ProducesResponseType(typeof(PaginatedBitacoraResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBitacora(
        Guid id,
        [FromQuery] DateTime? desde = null,
        [FromQuery] DateTime? hasta = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _mediator.Send(
                new GetExpedienteBitacoraQuery(id, desde, hasta, pagina, tamanoPagina), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:guid}/historial")]
    [ProducesResponseType(typeof(IReadOnlyList<CambioCampoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHistorial(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetExpedienteHistorialQuery(id), ct);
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
    public async Task<IActionResult> AddTarea(Guid id, [FromBody] CrearTareaRequest req, CancellationToken ct)
    {
        try
        {
            var tareaId = await _mediator.Send(new CrearTareaExpedienteCommand(
                id,
                req.Descripcion,
                UsuarioActualId,
                req.AsignadoAId,
                req.FechaVencimiento), ct);
            return CreatedAtAction(nameof(GetDetail), new { id }, new { id = tareaId });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}/tareas/{tareaId:guid}/completar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompletarTarea(Guid id, Guid tareaId, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new CompletarTareaExpedienteCommand(tareaId, id, UsuarioActualId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}

public record CrearExpedienteRequest(
    string NumeroExpediente,
    string Titulo,
    string? Descripcion = null,
    string? TipoExpediente = null,
    Guid? DepartamentoId = null,
    Guid? ResponsableId = null);

public record ActualizarExpedienteRequest(
    string? Titulo = null,
    string? Descripcion = null,
    string? TipoExpediente = null,
    Guid? DepartamentoId = null,
    Guid? ResponsableId = null,
    string? AccionEstado = null);

public record ExpedienteDocumentoRequest(Guid DocumentoId);

public record CrearHitoRequest(
    string Titulo,
    Domain.Enums.TipoHito Tipo,
    int Orden,
    string? Descripcion = null,
    DateTime? Fecha = null,
    Guid? ParentHitoId = null);

public record ActualizarHitoRequest(
    string? Titulo = null,
    string? Descripcion = null,
    int? Orden = null,
    bool? Completado = null,
    Guid? ParentHitoId = null);

public record CrearTareaRequest(
    string Descripcion,
    Guid? AsignadoAId = null,
    DateTime? FechaVencimiento = null);
