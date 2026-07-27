using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Application.Reportes.Interfaces;

/// <summary>
/// Builds dynamic queries for report data based on report type and filters.
/// Returns rows as dictionaries so column schemas can vary per report type.
/// </summary>
public interface IReporteQueryService
{
    /// <summary>
    /// Executes a report query for the given type and filters.
    /// </summary>
    /// <param name="tipo">The report type determining query logic.</param>
    /// <param name="filtros">Filter parameters applied to the query.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Dynamic rows with report-type-specific columns.</returns>
    Task<IReadOnlyList<Dictionary<string, object>>> QueryAsync(
        TipoReporte tipo,
        FiltrosReporte filtros,
        CancellationToken ct = default);
}
