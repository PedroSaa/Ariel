using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IReporteRepository
{
    Task AddAsync(Reporte reporte);
    Task<Reporte?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
