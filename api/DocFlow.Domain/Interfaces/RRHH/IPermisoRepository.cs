using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Interfaces.RRHH;

public sealed record PermisoFilters(
    Guid? SolicitanteId = null,
    EstadoSolicitudRrhh? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Page = 1,
    int PageSize = 20);

public interface IPermisoRepository
{
    Task AddAsync(Permiso permiso, CancellationToken cancellationToken = default);
    Task<Permiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Permiso> Items, int TotalCount)> GetListAsync(PermisoFilters filters, CancellationToken cancellationToken = default);
    Task SaveAsync(Permiso permiso, CancellationToken cancellationToken = default);
}
