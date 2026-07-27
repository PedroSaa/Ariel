using DocFlow.Domain.Enums;

namespace DocFlow.Application.Reportes.DTOs;

/// <summary>
/// DTO with the filter parameters for report generation requests.
/// Mirrors the domain <see cref="Domain.ValueObjects.FiltrosReporte"/> value object
/// but designed for API binding and validation.
/// </summary>
public record FiltrosReporteDto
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
