using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public interface IFacturaRepository
{
    Task AddAsync(Factura factura, CancellationToken cancellationToken = default);
    Task<Factura?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Factura?> GetByClaveDteAsync(Guid proveedorId, int tipoDte, long folio, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Factura> Items, int TotalCount)> GetListAsync(FacturaFilters filters, CancellationToken cancellationToken = default);
    Task SaveAsync(Factura factura, CancellationToken cancellationToken = default);
}

public record FacturaFilters
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SubBandeja { get; init; }
    public string? Formato { get; init; }
    public string? Proveedor { get; init; }
    public Guid? ProveedorId { get; init; }
    public DateTime? FechaDesde { get; init; }
    public DateTime? FechaHasta { get; init; }
    public EstadoFactura? Estado { get; init; }
}
