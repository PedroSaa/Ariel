using DocFlow.Domain.Entities.RRHH;

namespace DocFlow.Domain.Interfaces.RRHH;

public sealed record JornadaFilters(
    string? Nombre = null,
    bool? SoloActivas = null,
    int Page = 1,
    int PageSize = 20);

public interface IJornadaRepository
{
    Task AddAsync(Jornada jornada, CancellationToken cancellationToken = default);
    Task<Jornada?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Jornada> Items, int TotalCount)> GetListAsync(JornadaFilters filters, CancellationToken cancellationToken = default);
    Task SaveAsync(Jornada jornada, CancellationToken cancellationToken = default);
}
