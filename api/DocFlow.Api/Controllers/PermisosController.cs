using DocFlow.Api.Filters;
using DocFlow.Application.Admin.Permisos.DTOs;
using DocFlow.Application.Admin.Permisos.Queries;
using DocFlow.Application.Common.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/admin/permisos")]
[Authorize]
[RequireMfa]
public class PermisosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermisosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission("admin.roles.ver")]
    public async Task<ActionResult<IReadOnlyList<PermisoDto>>> GetAll()
        => Ok(await _mediator.Send(new ListPermisosQuery()));
}
