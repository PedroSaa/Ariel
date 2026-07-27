using DocFlow.Application.Despacho.Commands.DespacharDocumento;
using DocFlow.Application.Despacho.DTOs;
using DocFlow.Application.Despacho.Queries.GetAlertasPlazo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/despacho")]
[Authorize]
public class DespachoController : ControllerBase
{
    private readonly IMediator _mediator;

    public DespachoController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Despachar(
        [FromBody] DespacharRequest req,
        CancellationToken ct)
    {
        try
        {
            await _mediator.Send(new DespacharDocumentoCommand(
                req.DocumentoId, UsuarioActualId, req.Observacion), ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    [HttpGet("alertas-plazo")]
    [ProducesResponseType(typeof(IReadOnlyList<AlertaPlazoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAlertasPlazo(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAlertasPlazoQuery(), ct);
        return Ok(result);
    }
}

public record DespacharRequest(
    Guid DocumentoId,
    string? Observacion = null);
