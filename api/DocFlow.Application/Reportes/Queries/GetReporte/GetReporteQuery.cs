using DocFlow.Application.Reportes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Reportes.Queries.GetReporte;

/// <summary>
/// Loads a report by id and returns a DTO. Returns 404 if not found.
/// </summary>
public record GetReporteQuery(Guid Id) : IRequest<ReporteDto>;

// ── Handler ─────────────────────────────────────────────────────────────────

public class GetReporteQueryHandler : IRequestHandler<GetReporteQuery, ReporteDto>
{
    private readonly IReporteRepository _repo;

    public GetReporteQueryHandler(IReporteRepository repo) => _repo = repo;

    public async Task<ReporteDto> Handle(GetReporteQuery q, CancellationToken ct)
    {
        var reporte = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Reporte {q.Id} no encontrado.");

        return new ReporteDto(
            reporte.Id,
            reporte.Tipo.ToString(),
            reporte.Filtros,
            reporte.FechaGeneracion,
            reporte.GeneradoPorId,
            reporte.FormatoExportacion.ToString(),
            reporte.ArchivoRuta,
            null);
    }
}
