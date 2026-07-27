using DocFlow.Application.Bandeja.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Bandeja.Queries.GetBandeja;

public class GetBandejaQueryHandler : IRequestHandler<GetBandejaQuery, PaginatedBandejaResponse>
{
    private readonly IBandejaRepository _repo;

    public GetBandejaQueryHandler(IBandejaRepository repo) => _repo = repo;

    public async Task<PaginatedBandejaResponse> Handle(GetBandejaQuery q, CancellationToken ct)
    {
        var (items, total) = await _repo.GetBandejaAsync(
            q.UsuarioId, q.SubBandeja,
            q.FechaDesde, q.FechaHasta,
            q.Busqueda, q.Formato, q.Numero,
            q.Correlativo, q.FechaDocumento, q.Remitente, q.Destinatario, q.Materia, q.DestinoInterno, q.Estado, q.SortColumn, q.SortDirection,
            q.Pagina, q.TamanoPagina, ct);

        var dtos = items.Select(d => new BandejaItemDto(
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
                false, // TieneImagen: se implementa cuando exista la entidad ImagenDocumento
                d.Adjuntos.Any(),
                d.Referencias.Any(),
                d.Observaciones.Any(),
                d.TieneFirma)
        )).ToList();

        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedBandejaResponse(dtos, total, q.Pagina, totalPaginas);
    }
}
