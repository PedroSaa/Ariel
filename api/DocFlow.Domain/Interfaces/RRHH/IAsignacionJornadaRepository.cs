using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Interfaces.RRHH;

public sealed record AsignacionJornadaFilters(
    NivelAsignacionJornada? Nivel = null,
    Guid? DestinoId = null,
    Guid? JornadaId = null,
    bool? SoloVigentes = null,
    DateOnly? FechaReferencia = null,
    int Page = 1,
    int PageSize = 20);

public interface IAsignacionJornadaRepository
{
    Task AddAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default);

    Task<AsignacionJornada?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AsignacionJornada>> GetByDestinoAsync(
        NivelAsignacionJornada nivel,
        Guid destinoId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns assignments for (nivel, destinoId) that overlap the period [desde, hasta ?? MaxValue],
    /// optionally excluding one record (used during edits to ignore self).
    /// </summary>
    Task<IReadOnlyList<AsignacionJornada>> GetSolapadasAsync(
        NivelAsignacionJornada nivel,
        Guid destinoId,
        DateOnly desde,
        DateOnly? hasta,
        Guid? exceptId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<AsignacionJornada> Items, int TotalCount)> GetListAsync(
        AsignacionJornadaFilters filters,
        CancellationToken cancellationToken = default);

    Task SaveAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default);

    Task DeleteAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cascade resolution for a given trabajador on a date:
    /// (1) Returns the active Trabajador-level assignment if one exists;
    /// (2) else the active Departamento-level assignment for the trabajador's departamento;
    /// (3) else null.
    /// </summary>
    Task<AsignacionJornada?> GetAsignacionAplicableAsync(
        Guid trabajadorId,
        Guid departamentoId,
        DateOnly fecha,
        CancellationToken cancellationToken = default);
}
