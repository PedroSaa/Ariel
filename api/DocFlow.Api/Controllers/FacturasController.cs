using System.Security.Claims;
using DocFlow.Application.Facturas.Commands.AprobarFactura;
using DocFlow.Application.Facturas.Commands.PagarFactura;
using DocFlow.Application.Facturas.Commands.RechazarFactura;
using DocFlow.Application.Facturas.Commands.ValidarFactura;
using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Queries.GetFactura;
using DocFlow.Application.Facturas.Queries.ListFacturas;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/facturas")]
[Authorize]
[HasPermission("facturas.ver")]
public class FacturasController : ControllerBase
{
    private readonly IMediator _mediator;

    public FacturasController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a paginated list of facturas with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedFacturasResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? subBandeja = null,
        [FromQuery] string? formato = null,
        [FromQuery] string? proveedor = null,
        [FromQuery] Guid? proveedorId = null,
        [FromQuery] DateTime? fechaDesde = null,
        [FromQuery] DateTime? fechaHasta = null,
        [FromQuery] string? estado = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        EstadoFactura? estadoFactura = null;
        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoFactura>(estado, true, out var parsed))
            estadoFactura = parsed;

        var query = new ListFacturasQuery(
            SubBandeja: subBandeja,
            Formato: formato,
            Proveedor: proveedor,
            ProveedorId: proveedorId,
            FechaDesde: fechaDesde,
            FechaHasta: fechaHasta,
            Estado: estadoFactura,
            Page: page,
            PageSize: pageSize);

        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns factura detail with historial.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FacturaDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetFacturaQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Validates a factura — sets estado to Validada.
    /// </summary>
    [HttpPost("{id:guid}/validar")]
    [HasPermission("facturas.gestionar")]
    [ProducesResponseType(typeof(FacturaDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validar(Guid id, CancellationToken ct)
    {
        try
        {
            var cmd = new ValidarFacturaCommand(id, GetCurrentUserId());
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
    /// Approves a factura — sets estado to Aprobada.
    /// </summary>
    [HttpPost("{id:guid}/aprobar")]
    [HasPermission("facturas.gestionar")]
    [ProducesResponseType(typeof(FacturaDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aprobar(Guid id, CancellationToken ct)
    {
        try
        {
            var cmd = new AprobarFacturaCommand(id, GetCurrentUserId());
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
    /// Rejects a factura — sets estado to Rechazada with motivo.
    /// </summary>
    [HttpPost("{id:guid}/rechazar")]
    [HasPermission("facturas.gestionar")]
    [ProducesResponseType(typeof(FacturaDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rechazar(Guid id, [FromBody] RechazarFacturaRequest req, CancellationToken ct)
    {
        try
        {
            var cmd = new RechazarFacturaCommand(id, GetCurrentUserId(), req.Motivo);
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
    /// Pays a factura — sets estado to Pagada.
    /// </summary>
    [HttpPost("{id:guid}/pagar")]
    [HasPermission("facturas.gestionar")]
    [ProducesResponseType(typeof(FacturaDetalleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pagar(Guid id, CancellationToken ct)
    {
        try
        {
            var cmd = new PagarFacturaCommand(id, GetCurrentUserId());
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

public record RechazarFacturaRequest(string Motivo);
