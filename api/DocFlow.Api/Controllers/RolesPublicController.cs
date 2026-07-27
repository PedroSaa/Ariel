using DocFlow.Application.Admin.Roles.DTOs;
using DocFlow.Application.Admin.Roles.Queries.ListRoles;
using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
[HasPermission("admin.roles.ver")]
public class RolesPublicController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesPublicController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns all roles. Any authenticated user can access.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RolResumenDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var roles = await _mediator.Send(new ListRolesQuery(), ct);
        return Ok(roles.Select(r => new RolResumenDto(r.Id, r.Nombre, r.Descripcion, r.EsSistema)).ToList());
    }
}
