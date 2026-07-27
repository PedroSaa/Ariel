using DocFlow.Application.Bandeja.Commands;
using DocFlow.Application.Bandeja.DTOs;
using DocFlow.Application.Bandeja.Queries.GetBandeja;
using DocFlow.Application.Bandeja.Queries.GetDocumentoDetalle;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/bandeja")]
[Authorize]
[HasPermission("bandeja.ver")]
public class BandejaController : ControllerBase
{
    private readonly IMediator _mediator;

    public BandejaController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedBandejaResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBandeja(
        [FromQuery] string subBandeja = "principal",
        [FromQuery] string? fechaDesde = null,
        [FromQuery] string? fechaHasta = null,
        [FromQuery] string? busqueda = null,
        [FromQuery] string? formato = null,
        [FromQuery] string? numero = null,
        [FromQuery] int? correlativo = null,
        [FromQuery] string? fechaDocumento = null,
        [FromQuery] string? remitente = null,
        [FromQuery] string? destinatario = null,
        [FromQuery] string? materia = null,
        [FromQuery] string? destinoInterno = null,
        [FromQuery] string? estado = null,
        [FromQuery] string? sortColumn = null,
        [FromQuery] string? sortDirection = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 50,
        CancellationToken ct = default)
    {
        var sub = Enum.TryParse<SubBandeja>(subBandeja, true, out var parsedSub)
            ? parsedSub : SubBandeja.Principal;

        DateOnly? parsedFechaDesde = null;
        if (fechaDesde is not null)
        {
            if (!DateOnly.TryParse(fechaDesde, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaDesdeValue))
                return BadRequest(new { mensaje = "El parámetro fechaDesde es inválido." });

            parsedFechaDesde = fechaDesdeValue;
        }

        DateOnly? parsedFechaHasta = null;
        if (fechaHasta is not null)
        {
            if (!DateOnly.TryParse(fechaHasta, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaHastaValue))
                return BadRequest(new { mensaje = "El parámetro fechaHasta es inválido." });

            parsedFechaHasta = fechaHastaValue;
        }

        DateOnly? parsedFechaDocumento = null;
        if (fechaDocumento is not null)
        {
            if (!DateOnly.TryParse(fechaDocumento, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaDocumentoValue))
                return BadRequest(new { mensaje = "El parámetro fechaDocumento es inválido." });

            parsedFechaDocumento = fechaDocumentoValue;
        }

        var query = new GetBandejaQuery(
            UsuarioActualId, sub,
            parsedFechaDesde,
            parsedFechaHasta,
            busqueda, formato, numero, correlativo, parsedFechaDocumento, remitente, destinatario, materia, destinoInterno, estado, sortColumn, sortDirection,
            pagina, tamanoPagina);

        try
        {
            var result = await _mediator.Send(query, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al cargar la bandeja.", detalle = ex.Message });
        }
    }

    [HttpGet("{id:guid}/detalle")]
    [ProducesResponseType(typeof(DocumentoDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetDocumentoDetalleQuery(id, UsuarioActualId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{id:guid}/recibir")]
    [HasPermission("bandeja.recibir")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Recibir(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new RecibirDocumentoCommand(id, UsuarioActualId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/derivar")]
    [HasPermission("bandeja.derivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Derivar(Guid id, [FromBody] DerivarRequest req, CancellationToken ct)
    {
        await _mediator.Send(new DerivarDocumentoCommand(id, UsuarioActualId, req.DestinatarioId, req.DepartamentoId, req.Observacion), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/reenviar")]
    [HasPermission("bandeja.reenviar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Reenviar(Guid id, [FromBody] ReenviarRequest req, CancellationToken ct)
    {
        await _mediator.Send(new ReenviarDocumentoCommand(id, UsuarioActualId, req.DestinatarioId, req.Observacion), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/devolver")]
    [HasPermission("bandeja.devolver")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Devolver(Guid id, [FromBody] ObservacionRequest req, CancellationToken ct)
    {
        await _mediator.Send(new DevolverDocumentoCommand(id, UsuarioActualId, req.Observacion), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/archivar")]
    [HasPermission("bandeja.archivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Archivar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new ArchivarDocumentoCommand(id, UsuarioActualId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/anular")]
    [Authorize(Roles = "Administrador")]
    [HasPermission("bandeja.anular")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Anular(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new AnularDocumentoCommand(id, UsuarioActualId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/destacar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Destacar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DestacarDocumentoCommand(id, UsuarioActualId), ct);
        return NoContent();
    }
}

public record DerivarRequest(Guid DestinatarioId, Guid? DepartamentoId, string? Observacion);
public record ReenviarRequest(Guid DestinatarioId, string? Observacion);
public record ObservacionRequest(string? Observacion);
