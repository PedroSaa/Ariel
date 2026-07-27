using System.Security.Claims;
using DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;
using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Application.Marcajes.Queries.GetMarcajesHistorial;
using DocFlow.Application.Marcajes.Queries.GetMarcajesHoy;
using DocFlow.Application.Marcajes.Queries.GetResumenDepartamentoMarcajes;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/marcajes")]
[Authorize]
public class MarcajesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MarcajesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [ProducesResponseType(typeof(MarcajeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarMarcajeRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(
                new RegistrarMarcajeCommand(GetCurrentUserId(), GetCurrentUserId(), request.Tipo, request.Ubicacion),
                ct);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    [HttpGet("hoy")]
    [ProducesResponseType(typeof(IReadOnlyList<MarcajeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetHoy(CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetMarcajesHoyQuery(GetCurrentUserId()), ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    [HttpGet("historial")]
    [ProducesResponseType(typeof(PaginatedMarcajesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetHistorial(
        [FromQuery(Name = "pageNumber")] int pageNumber = 1,
        [FromQuery(Name = "pageSize")] int pageSize = 20,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _mediator.Send(
                new GetMarcajesHistorialQuery(GetCurrentUserId(), pageNumber, pageSize),
                ct);

            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    [HttpGet("equipo/resumen")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(PaginatedResumenDepartamentoMarcajesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetResumenEquipo(
        [FromQuery] Guid departamentoId,
        [FromQuery] DateOnly? fecha = null,
        [FromQuery(Name = "pageNumber")] int pageNumber = 1,
        [FromQuery(Name = "pageSize")] int pageSize = 20,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _mediator.Send(
                new GetResumenDepartamentoMarcajesQuery(
                    departamentoId,
                    fecha ?? DateOnly.FromDateTime(DateTime.UtcNow),
                    pageNumber,
                    pageSize),
                ct);

            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null
            ? Guid.Parse(userId)
            : throw new UnauthorizedAccessException("Token inválido.");
    }
}

public record RegistrarMarcajeRequest(TipoMarcaje Tipo, string? Ubicacion = null);
