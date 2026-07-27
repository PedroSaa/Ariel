using DocFlow.Domain.Entities.NumeracionesDocumento;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Service for atomic counter operations (increment, create, override, deactivate, query).
/// </summary>
public interface ICounterService
{
    /// <summary>
    /// Atomically gets the next value for the counter identified by <paramref name="key"/>.
    /// Uses DB-level pessimistic locking (SELECT ... FOR UPDATE).
    /// Handles periodic resets (ANUAL/MENSUAL) automatically.
    /// </summary>
    Task<long> NextValueAsync(CounterKey key, string periodicidad = "CONTINUO", CancellationToken ct = default);

    /// <summary>
    /// Creates a new counter with the given key and initial value.
    /// </summary>
    Task<ContadorNumeracion> CreateCounterAsync(CounterKey key, long valorInicial = 0, string periodicidad = "CONTINUO", CancellationToken ct = default);

    /// <summary>
    /// Sets the counter to a specific value. Useful for administrative overrides.
    /// </summary>
    Task<ContadorNumeracion> SetCounterValueAsync(Guid id, long valor, CancellationToken ct = default);

    /// <summary>
    /// Deactivates a counter (soft delete — Activo = false).
    /// </summary>
    Task DeactivateCounterAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Reactivates a previously deactivated counter.
    /// </summary>
    Task<ContadorNumeracion> ReactivateCounterAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets a counter by its ID. Throws <see cref="KeyNotFoundException"/> if not found.
    /// </summary>
    Task<ContadorNumeracion> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets the total count of counters matching the optional filters.
    /// </summary>
    Task<int> GetCountAsync(bool? activo = null, string? codigoContador = null, string? orgDepCod = null, CancellationToken ct = default);

    /// <summary>
    /// Gets a paginated list of counters matching the optional filters.
    /// </summary>
    Task<IReadOnlyList<ContadorNumeracion>> GetPaginatedAsync(int page, int pageSize, bool? activo = null, string? codigoContador = null, string? orgDepCod = null, CancellationToken ct = default);
}
