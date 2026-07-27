using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Interfaces;

public interface IOirsRepository
{
    Task AddAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
    Task<SolicitudOirs?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SolicitudOirs?> GetByCodigoSeguimientoAsync(CodigoSeguimientoOirs codigoSeguimiento, CancellationToken cancellationToken = default);
    Task<int> GetNextSecuenciaAsync(int anio, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<SolicitudOirs> Items, int TotalCount)> GetListAsync(OirsQueryFilters filters, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<SolicitudOirs> Items, int TotalCount)> GetOficinaBandejaAsync(OirsOficinaFilters filters, CancellationToken cancellationToken = default);
    Task SaveAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
}

public record OirsQueryFilters
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? Busqueda { get; init; }
    public EstadoOIRS? Estado { get; init; }
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
}

public record OirsOficinaFilters
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? Busqueda { get; init; }
    public EstadoOIRS? Estado { get; init; }
    public Guid? UnidadDestinoId { get; init; }
}