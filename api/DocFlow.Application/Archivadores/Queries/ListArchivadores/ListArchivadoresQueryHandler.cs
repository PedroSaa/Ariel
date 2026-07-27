using DocFlow.Application.Archivadores.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Archivadores.Queries.ListArchivadores;

public class ListArchivadoresQueryHandler : IRequestHandler<ListArchivadoresQuery, PaginatedArchivadoresResponse>
{
    private readonly IArchivadorRepository _repo;

    public ListArchivadoresQueryHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task<PaginatedArchivadoresResponse> Handle(ListArchivadoresQuery q, CancellationToken ct)
    {
        var (items, total) = await _repo.SearchAsync(
            q.Anio,
            q.Mes,
            q.Estado,
            q.Busqueda,
            q.Pagina,
            q.TamanoPagina,
            ct);

        var dtos = items.Select(a => new ArchiverItemDto(
            a.Id,
            a.Anio,
            a.Mes,
            a.Caja,
            a.Descripcion,
            a.Estado.ToString(),
            a.Estado == Domain.Enums.EstadoArchivador.EnPrestamo,
            a.CreadoEn.ToString("yyyy-MM-dd")
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedArchivadoresResponse(dtos, total, q.Pagina, totalPaginas);
    }
}
