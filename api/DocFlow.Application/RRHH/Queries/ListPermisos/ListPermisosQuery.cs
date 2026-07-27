using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.ListPermisos;

public record ListPermisosQuery(
    Guid? SolicitanteId = null,
    EstadoSolicitudRrhh? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedRrhhResponse<PermisoListItemDto>>;

public class ListPermisosHandler : IRequestHandler<ListPermisosQuery, PaginatedRrhhResponse<PermisoListItemDto>>
{
    private readonly IPermisoRepository _repo;

    public ListPermisosHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PaginatedRrhhResponse<PermisoListItemDto>> Handle(ListPermisosQuery q, CancellationToken ct)
    {
        var filters = new PermisoFilters(
            q.SolicitanteId,
            q.Estado,
            q.FechaDesde,
            q.FechaHasta,
            q.Page,
            q.PageSize);

        var (items, total) = await _repo.GetListAsync(filters, ct);

        var totalPaginas = q.PageSize > 0 ? (int)Math.Ceiling((double)total / q.PageSize) : 1;

        return new PaginatedRrhhResponse<PermisoListItemDto>(
            items.Select(PermisoDtoMapper.ToListItem).ToList(),
            total,
            q.Page,
            totalPaginas);
    }
}
