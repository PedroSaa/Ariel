using DocFlow.Api.Filters;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Commands.EliminarSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForplaPdf;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeForplas;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers.Catalogos;

[ApiController]
[Route("api/admin/catalogos/plantillas")]
[Authorize]
[RequireMfa]
public class AdminCatalogosPlantillasController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminCatalogosPlantillasController(ISender mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(IReadOnlyList<SeForplaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListSeForplaQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{codForm}")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(typeof(SeForplaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string codForm, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetSeForplaQuery(codForm), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{codForm}/pdf")]
    [HasPermission("admin.catalogos.ver")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetPdf(string codForm, CancellationToken ct)
    {
        try
        {
            var (fileBytes, _) = await _mediator.Send(new GetSeForplaPdfQuery(codForm), ct);
            return File(fileBytes, "application/pdf");
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { mensaje = ex.Message });
        }
    }

    [HttpPost]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(typeof(SeForplaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CrearSeForplaRequest req, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new CrearSeForplaCommand(req.CodForm, req.Usucod, req.TipoCod, req.NomForm, req.BlobForm, req.SisForm, req.ObsForm, req.ExtForm, req.Alto, req.Ancho), ct);
            return CreatedAtAction(nameof(GetById), new { codForm = result.CodForm }, result);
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

    [HttpPut("{codForm}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string codForm, [FromBody] ActualizarSeForplaRequest req, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new ActualizarSeForplaCommand(codForm, req.TipoCod, req.NomForm, req.BlobForm, req.SisForm, req.ObsForm, req.ExtForm, req.Alto, req.Ancho), ct);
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

    [HttpDelete("{codForm}")]
    [HasPermission("admin.catalogos.editar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string codForm, CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new EliminarSeForplaCommand(codForm), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}

public record CrearSeForplaRequest(string CodForm, string Usucod, short? TipoCod, string NomForm, byte[] BlobForm, string SisForm, string? ObsForm, string ExtForm, double? Alto = null, double? Ancho = null);
public record ActualizarSeForplaRequest(short? TipoCod, string NomForm, byte[] BlobForm, string SisForm, string? ObsForm, string ExtForm, double? Alto = null, double? Ancho = null);
