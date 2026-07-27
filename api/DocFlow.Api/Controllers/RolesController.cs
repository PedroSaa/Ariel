using DocFlow.Api.Filters;
using DocFlow.Application.Admin.Permisos.Commands;
using DocFlow.Application.Admin.Roles.Commands.ActualizarRol;
using DocFlow.Application.Admin.Roles.Commands.CrearRol;
using DocFlow.Application.Admin.Roles.Commands.EliminarRol;
using DocFlow.Application.Admin.Roles.DTOs;
using DocFlow.Application.Admin.Roles.Queries.GetRol;
using DocFlow.Application.Admin.Roles.Queries.ListRoles;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/admin/roles")]
[Authorize]
[RequireMfa]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission("admin.roles.ver")]
    public async Task<ActionResult<IReadOnlyList<RolDto>>> GetAll()
        => Ok(await _mediator.Send(new ListRolesQuery()));

    [HttpGet("{id:guid}")]
    [HasPermission("admin.roles.ver")]
    [ProducesResponseType(typeof(RolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RolDto>> GetById(Guid id)
    {
        try
        {
            return Ok(await _mediator.Send(new GetRolQuery(id)));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost]
    [HasPermission("admin.roles.crear")]
    public async Task<ActionResult<RolDto>> Create(CrearRolCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission("admin.roles.editar")]
    public async Task<ActionResult<RolDto>> Update(Guid id, ActualizarRolCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("admin.roles.eliminar")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _mediator.Send(new EliminarRolCommand(id));
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{id:guid}/permisos")]
    [HasPermission("admin.roles.permisos")]
    [ProducesResponseType(typeof(RolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RolDto>> GetPermisos(Guid id)
    {
        try
        {
            return Ok(await _mediator.Send(new GetRolQuery(id)));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:guid}/permisos")]
    [HasPermission("admin.roles.permisos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignPermisos(Guid id, [FromBody] AssignPermisosRequest request)
    {
        if (request.PermisoIds is null)
            return BadRequest(new { mensaje = "La lista de permisos es obligatoria." });

        try
        {
            await _mediator.Send(new AsignarPermisosRolCommand(id, request.PermisoIds));
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    public record AssignPermisosRequest(IEnumerable<Guid> PermisoIds);
}
