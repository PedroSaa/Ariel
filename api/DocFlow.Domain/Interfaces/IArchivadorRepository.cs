using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IArchivadorRepository
{
    Task<Archivador?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task SaveAsync(Archivador archivador, CancellationToken ct = default);
    Task<Prestamo?> GetPrestamoActivoAsync(Guid archivadorId, CancellationToken ct = default);
    Task AddPrestamoAsync(Prestamo prestamo, CancellationToken ct = default);
    Task UpdatePrestamoAsync(Prestamo prestamo, CancellationToken ct = default);
}
