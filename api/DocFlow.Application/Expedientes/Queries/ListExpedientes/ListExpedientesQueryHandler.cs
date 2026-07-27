using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.ListExpedientes;

public class ListExpedientesQueryHandler : IRequestHandler<ListExpedientesQuery, PaginatedExpedientesResponse>
{
    private readonly IExpedienteRepository _repo;

    public ListExpedientesQueryHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<PaginatedExpedientesResponse> Handle(ListExpedientesQuery q, CancellationToken ct)
    {
        var (items, total) = await _repo.SearchAsync(
            q.Busqueda,
            q.Estado,
            q.Tipo,
            q.DepartamentoId,
            q.ResponsableId,
            q.FechaDesde,
            q.FechaHasta,
            q.SortColumn,
            q.SortDirection,
            q.Pagina,
            q.TamanoPagina,
            ct);

        var dtos = items.Select(e => new ExpedienteItemDto(
            e.Id,
            e.NumeroExpediente,
            e.Titulo,
            e.Descripcion,
            e.TipoExpediente,
            e.Estado.ToString(),
            e.FechaCreacion.ToString("yyyy-MM-dd"),
            e.FechaCierre,
            e.DepartamentoId,
            e.Departamento?.Nombre,
            e.ResponsableId,
            e.Responsable?.NombreCompleto,
            e.Documentos?.Count ?? 0,
            e.Tareas?.Count ?? 0
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedExpedientesResponse(dtos, total, q.Pagina, totalPaginas);
    }
}
