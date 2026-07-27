using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetAsignacionesJornada;

public record GetAsignacionesJornadaQuery(
    NivelAsignacionJornada? Nivel = null,
    Guid? DestinoId = null,
    Guid? JornadaId = null,
    bool? SoloVigentes = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedAsignacionesJornadaResponse>;

public class GetAsignacionesJornadaHandler
    : IRequestHandler<GetAsignacionesJornadaQuery, PaginatedAsignacionesJornadaResponse>
{
    private readonly IAsignacionJornadaRepository _repo;
    private readonly IJornadaRepository _jornadas;

    public GetAsignacionesJornadaHandler(
        IAsignacionJornadaRepository repo,
        IJornadaRepository jornadas)
    {
        _repo = repo;
        _jornadas = jornadas;
    }

    public async Task<PaginatedAsignacionesJornadaResponse> Handle(
        GetAsignacionesJornadaQuery q,
        CancellationToken ct)
    {
        var page = q.Page > 0 ? q.Page : 1;
        var pageSize = q.PageSize > 0 ? q.PageSize : 20;

        // Fix C: use Chile local date for vigencia check, not UTC date
        var today = JornadaTimeZone.Today();
        var filters = new AsignacionJornadaFilters(
            q.Nivel, q.DestinoId, q.JornadaId, q.SoloVigentes,
            q.SoloVigentes == true ? today : null,
            page, pageSize);

        var (items, total) = await _repo.GetListAsync(filters, ct);

        var totalPaginas = pageSize > 0 ? (int)Math.Ceiling((double)total / pageSize) : 1;

        // Fix B: resolve jornada names for the current page only (no full-table load)
        var jornadaNameCache = new Dictionary<Guid, string>();
        foreach (var jornadaId in items.Select(a => a.JornadaId).Distinct())
        {
            var jornada = await _jornadas.GetByIdAsync(jornadaId, ct);
            jornadaNameCache[jornadaId] = jornada?.Nombre ?? string.Empty;
        }

        var dtos = items
            .Select(a => AsignacionJornadaDtoMapper.ToDto(a, jornadaNameCache.GetValueOrDefault(a.JornadaId, string.Empty)))
            .ToList();

        return new PaginatedAsignacionesJornadaResponse(dtos, total, page, totalPaginas);
    }
}
