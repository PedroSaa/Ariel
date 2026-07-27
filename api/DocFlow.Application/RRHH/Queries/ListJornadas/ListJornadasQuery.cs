using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.ListJornadas;

public record ListJornadasQuery(
    string? Nombre = null,
    bool? SoloActivas = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedJornadasResponse>;

public class ListJornadasHandler : IRequestHandler<ListJornadasQuery, PaginatedJornadasResponse>
{
    private readonly IJornadaRepository _repo;

    public ListJornadasHandler(IJornadaRepository repo) => _repo = repo;

    public async Task<PaginatedJornadasResponse> Handle(ListJornadasQuery q, CancellationToken ct)
    {
        var page = q.Page > 0 ? q.Page : 1;
        var pageSize = q.PageSize > 0 ? q.PageSize : 20;

        var filters = new JornadaFilters(q.Nombre, q.SoloActivas, page, pageSize);
        var (items, total) = await _repo.GetListAsync(filters, ct);

        var totalPaginas = pageSize > 0 ? (int)Math.Ceiling((double)total / pageSize) : 1;

        return new PaginatedJornadasResponse(
            items.Select(JornadaDtoMapper.ToResumen).ToList(),
            total,
            page,
            totalPaginas);
    }
}
