using DocFlow.Application.Bandeja.DTOs;
using DocFlow.Application.Documentos.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Documentos.Queries.SearchDocumentos;

public class SearchDocumentsQueryHandler : IRequestHandler<SearchDocumentsQuery, PaginatedResult<DocumentoSearchItemDto>>
{
    private readonly IDocumentoRepository _repo;

    public SearchDocumentsQueryHandler(IDocumentoRepository repo) => _repo = repo;

    public async Task<PaginatedResult<DocumentoSearchItemDto>> Handle(SearchDocumentsQuery q, CancellationToken ct)
    {
        var (items, total) = await _repo.SearchAsync(
            q.Remitente, q.Destinatario, q.Estado,
            q.DepartamentoId,
            q.FechaDesde, q.FechaHasta,
            q.Formato, q.Materia, q.Numero,
            q.Correlativo,
            q.SortColumn, q.SortDirection,
            q.Pagina, q.TamanoPagina, ct);

        var dtos = items.Select(d => new DocumentoSearchItemDto(
            d.Id,
            d.Correlativo,
            d.Numero,
            d.FechaDocumento.ToString("yyyy-MM-dd"),
            d.Formato.ToString(),
            d.EsExterno ? d.Remitente : (d.Creador?.NombreCompleto ?? d.Remitente),
            d.Destinatario?.NombreCompleto ?? string.Empty,
            d.Estado.ToString(),
            d.Prioridad,
            d.Materia,
            d.Destacado,
            new IndicadoresDto(
                d.Tareas.Any(),
                false,
                d.Adjuntos.Any(),
                d.Referencias.Any(),
                d.Observaciones.Any(),
                d.TieneFirma)
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedResult<DocumentoSearchItemDto>(dtos, total, q.Pagina, totalPaginas);
    }
}
