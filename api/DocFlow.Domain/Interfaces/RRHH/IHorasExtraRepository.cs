using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Interfaces.RRHH;

public sealed record HorasExtraFilters(
    Guid? FuncionarioId = null,
    EstadoSolicitudRrhh? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Page = 1,
    int PageSize = 20);

public interface IHorasExtraRepository
{
    Task AddAsync(HorasExtra horasExtra, CancellationToken cancellationToken = default);
    Task<HorasExtra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<HorasExtra> Items, int TotalCount)> GetListAsync(HorasExtraFilters filters, CancellationToken cancellationToken = default);
    Task SaveAsync(HorasExtra horasExtra, CancellationToken cancellationToken = default);
}
