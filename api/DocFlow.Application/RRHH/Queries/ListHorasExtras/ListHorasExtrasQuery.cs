using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.ListHorasExtras;

public record ListHorasExtrasQuery(
    Guid? FuncionarioId = null,
    EstadoSolicitudRrhh? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedRrhhResponse<HorasExtraListItemDto>>;

public class ListHorasExtrasHandler : IRequestHandler<ListHorasExtrasQuery, PaginatedRrhhResponse<HorasExtraListItemDto>>
{
    private readonly IHorasExtraRepository _repo;

    public ListHorasExtrasHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<PaginatedRrhhResponse<HorasExtraListItemDto>> Handle(ListHorasExtrasQuery q, CancellationToken ct)
    {
        var filters = new HorasExtraFilters(
            q.FuncionarioId,
            q.Estado,
            q.FechaDesde,
            q.FechaHasta,
            q.Page,
            q.PageSize);

        var (items, total) = await _repo.GetListAsync(filters, ct);

        var totalPaginas = q.PageSize > 0 ? (int)Math.Ceiling((double)total / q.PageSize) : 1;

        return new PaginatedRrhhResponse<HorasExtraListItemDto>(
            items.Select(HorasExtraDtoMapper.ToListItem).ToList(),
            total,
            q.Page,
            totalPaginas);
    }
}
