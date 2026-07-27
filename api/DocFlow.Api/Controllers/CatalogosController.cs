using DocFlow.Application.Catalogos.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/catalogos")]
[Authorize]
public class CatalogosController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogosController(IMediator mediator) => _mediator = mediator;

    [HttpGet("usuarios")]
    public async Task<IActionResult> GetUsuarios(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUsuariosQuery(), ct);
        return Ok(result);
    }

    [HttpGet("departamentos")]
    public async Task<IActionResult> GetDepartamentos(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDepartamentosQuery(), ct);
        return Ok(result);
    }

    [HttpGet("formatos-documento")]
    public async Task<IActionResult> GetFormatos(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetFormatosDocumentoQuery(), ct);
        return Ok(result);
    }

    [HttpGet("estados")]
    public async Task<IActionResult> GetEstados(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetEstadosDocumentoQuery(), ct);
        return Ok(result);
    }

    [HttpGet("categorias")]
    public async Task<IActionResult> GetCategorias(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCategoriasDocumentoQuery(), ct);
        return Ok(result);
    }
}
