using DocFlow.Domain.Enums;

namespace DocFlow.Domain.ValueObjects;

/// <summary>
/// Immutable value object representing the filters applied to a report.
/// Serialized as JSON and stored in <see cref="Entities.Reporte.Filtros"/>.
/// </summary>
public sealed record FiltrosReporte
{
    public DateTime? FechaInicio { get; init; }
    public DateTime? FechaFin { get; init; }
    public TipoFormato? FormatoDocumento { get; init; }
    public Guid? DepartamentoId { get; init; }
    public int? CorrelativoInicio { get; init; }
    public int? CorrelativoFin { get; init; }

    /// <summary>
    /// Returns true when at least one filter has a non-null value.
    /// </summary>
    public bool HasAnyFilter() =>
        FechaInicio.HasValue ||
        FechaFin.HasValue ||
        FormatoDocumento.HasValue ||
        DepartamentoId.HasValue ||
        CorrelativoInicio.HasValue ||
        CorrelativoFin.HasValue;
}
