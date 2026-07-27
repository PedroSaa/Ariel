using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.DocDigital.Queries.ListDocDigitalDocumentos;

/// <summary>
/// Returns a paginated list of registered DocDigital documents with optional filters.
/// </summary>
public record ListDocDigitalDocumentosQuery(
    string? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedDocDigitalResponse>;

public class ListDocDigitalDocumentosHandler : IRequestHandler<ListDocDigitalDocumentosQuery, PaginatedDocDigitalResponse>
{
    private readonly IDocDigitalDocumentoRepository _repo;

    public ListDocDigitalDocumentosHandler(IDocDigitalDocumentoRepository repo) => _repo = repo;

    public async Task<PaginatedDocDigitalResponse> Handle(
        ListDocDigitalDocumentosQuery q,
        CancellationToken ct)
    {
        EstadoSeguimiento? estado = null;
        if (!string.IsNullOrWhiteSpace(q.Estado) && Enum.TryParse<EstadoSeguimiento>(q.Estado, ignoreCase: true, out var parsed))
            estado = parsed;

        var (items, total) = await _repo.GetAllAsync(
            estado, q.FechaDesde, q.FechaHasta,
            q.Pagina, q.TamanoPagina, ct);

        var dtos = items.Select(d => new DocDigitalDocumentoDto(
            d.Id,
            d.DocumentoId,
            d.DocDigitalId,
            d.Cite,
            d.Estado.ToString(),
            d.FechaUltimaActualizacion
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedDocDigitalResponse(dtos, total, q.Pagina, totalPaginas);
    }
}
