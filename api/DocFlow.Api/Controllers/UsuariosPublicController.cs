using DocFlow.Application.Admin.Usuarios.DTOs;
using DocFlow.Application.Admin.Usuarios.Queries.GetUsuario;
using DocFlow.Application.Admin.Usuarios.Queries.ListUsuarios;
using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Application.Common.Authorization;
using DocFlow.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize]
[HasPermission("admin.usuarios.ver")]
public class UsuariosPublicController : ControllerBase
{
    private readonly ISender _mediator;

    public UsuariosPublicController(ISender mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a paginated list of users. Any authenticated user can access.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UsuarioResumenDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ListUsuariosQuery(page, pageSize), ct);
        var summary = new PagedResult<UsuarioResumenDto>(
            result.Items.Select(u => new UsuarioResumenDto(u.Id, u.NombreCompleto, u.Email, u.Rol, u.DepartamentoId)).ToList(),
            result.Total,
            result.Page,
            result.TotalPaginas);
        return Ok(summary);
    }

    /// <summary>
    /// Returns a single user by ID. Returns 404 if not found.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioResumenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetUsuarioQuery(id), ct);
            return Ok(new UsuarioResumenDto(result.Id, result.NombreCompleto, result.Email, result.Rol, result.DepartamentoId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
