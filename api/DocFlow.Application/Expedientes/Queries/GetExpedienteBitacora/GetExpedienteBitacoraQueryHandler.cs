using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpedienteBitacora;

public class GetExpedienteBitacoraQueryHandler : IRequestHandler<GetExpedienteBitacoraQuery, PaginatedBitacoraResponse>
{
    private readonly IExpedienteRepository _repo;

    public GetExpedienteBitacoraQueryHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<PaginatedBitacoraResponse> Handle(GetExpedienteBitacoraQuery q, CancellationToken ct)
    {
        var entradas = await _repo.GetBitacoraAsync(
            q.ExpedienteId,
            q.Desde,
            q.Hasta,
            q.Pagina,
            q.TamanoPagina,
            ct);

        var items = entradas
            .Select(b => new BitacoraItemDto(
                b.Id,
                b.Fecha.ToString("o"),
                b.UsuarioId,
                b.Usuario?.NombreCompleto,
                b.Accion,
                b.Detalle,
                b.EntidadAfectada))
            .ToList();

        // Para paginación: obtener total de entradas de bitácora
        var todas = await _repo.GetBitacoraAsync(
            q.ExpedienteId,
            q.Desde,
            q.Hasta,
            1,
            int.MaxValue,
            ct);

        int total = todas.Count;
        int totalPaginas = total == 0 ? 1 : (int)Math.Ceiling((double)total / q.TamanoPagina);

        return new PaginatedBitacoraResponse(items, total, q.Pagina, totalPaginas);
    }
}
