using DocFlow.Application.Proveedores.Commands.ActivarProveedor;
using DocFlow.Application.Proveedores.Commands.ActualizarProveedor;
using DocFlow.Application.Proveedores.Commands.CrearProveedor;
using DocFlow.Application.Proveedores.Commands.DesactivarProveedor;
using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Application.Proveedores.Queries.GetProveedor;
using DocFlow.Application.Proveedores.Queries.ListProveedores;
using DocFlow.Application.Proveedores.Queries.VerificarChileProveedor;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/proveedores")]
[Authorize]
[HasPermission("proveedores.ver")]
public class ProveedoresController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProveedoresController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Creates a new provider. RUT is validated via modulo-11.
    /// Returns 201 with the created ProveedorDto.
    /// </summary>
    [HttpPost]
    [HasPermission("proveedores.gestionar")]
    [ProducesResponseType(typeof(ProveedorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CrearProveedorRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new CrearProveedorCommand(
                req.Rut,
                req.Nombre,
                req.Giro,
                req.Direccion,
                req.Telefono,
                req.Email,
                req.Contacto,
                req.VerificarChileProveedor);

            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Updates mutable fields of an existing provider.
    /// RUT is immutable — changing it returns 400.
    /// Returns 200 on success.
    /// </summary>
    [HttpPut("{id:guid}")]
    [HasPermission("proveedores.gestionar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] ActualizarProveedorRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new ActualizarProveedorCommand(
                id,
                req.Nombre,
                req.Giro,
                req.Direccion,
                req.Telefono,
                req.Email,
                req.Contacto,
                req.Rut);

            await _mediator.Send(cmd, ct);
            return Ok();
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

    /// <summary>
    /// Activates a provider (sets Estado = Activo).
    /// Idempotent — returns 200 even if already active.
    /// </summary>
    [HttpPut("{id:guid}/activar")]
    [HasPermission("proveedores.gestionar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActivarProveedorCommand(id), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Deactivates a provider (sets Estado = Inactivo).
    /// Idempotent — returns 200 even if already inactive.
    /// </summary>
    [HttpPut("{id:guid}/desactivar")]
    [HasPermission("proveedores.gestionar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new DesactivarProveedorCommand(id), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns a paginated list of providers.
    /// Supports search (partial match on nombre, RUT, giro) and inactive filtering.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedProveedoresResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool incluirInactivos = false,
        CancellationToken ct = default)
    {
        var query = new ListProveedoresQuery(search, page, pageSize, incluirInactivos);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns a single provider by ID.
    /// Returns 404 if not found.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProveedorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetProveedorQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Verifies a RUT against ChileProveedor external service.
    /// Returns auto-fill data when found, or a warning when not.
    /// </summary>
    [HttpPost("verificar")]
    [ProducesResponseType(typeof(ChileProveedorResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Verify(
        [FromBody] VerificarRequest req,
        CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(
                new VerificarChileProveedorQuery(req.Rut), ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}

// ── Request DTOs (controller-level) ──

public record CrearProveedorRequest(
    string Rut,
    string Nombre,
    string Giro,
    string? Direccion = null,
    string? Telefono = null,
    string? Email = null,
    string? Contacto = null,
    bool VerificarChileProveedor = false);

public record ActualizarProveedorRequest(
    string? Nombre = null,
    string? Giro = null,
    string? Direccion = null,
    string? Telefono = null,
    string? Email = null,
    string? Contacto = null,
    string? Rut = null);

public record VerificarRequest(string Rut);
