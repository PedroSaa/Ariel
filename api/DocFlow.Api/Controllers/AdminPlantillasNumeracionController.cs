using DocFlow.Application.Numeracion.Commands.CreatePlantilla;
using DocFlow.Application.Numeracion.Commands.TogglePlantilla;
using DocFlow.Application.Numeracion.Commands.UpdatePlantilla;
using DocFlow.Application.Numeracion.DTOs;
using DocFlow.Application.Numeracion.Queries.ListPlantillas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

/// <summary>
/// Admin controller for plantillas de numeración CRUD.
/// All endpoints require Administrador role.
/// </summary>
[ApiController]
[Route("api/admin/numeracion/plantillas")]
[Authorize(Roles = "Administrador")]
public class AdminPlantillasNumeracionController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminPlantillasNumeracionController(ISender mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(List<PlantillaNumeracionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] bool? soloActivos = null,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ListPlantillasQuery(soloActivos), ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PlantillaNumeracionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlantillaRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new CreatePlantillaCommand(req.Id, req.Descripcion, req.Patron);
            var result = await _mediator.Send(cmd, ct);
            return Created("", result);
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

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PlantillaNumeracionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePlantillaRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new UpdatePlantillaCommand(id, req.Descripcion, req.Patron);
            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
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

    [HttpPut("{id:int}/toggle")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Toggle(int id, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new TogglePlantillaCommand(id), ct);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}

public record CreatePlantillaRequest(int Id, string Descripcion, string Patron);
public record UpdatePlantillaRequest(string Descripcion, string Patron);
