using DocFlow.Domain.Enums;

namespace DocFlow.Application.Reportes.DTOs;

/// <summary>
/// Request input for generating a new report.
/// </summary>
public record GenerarReporteRequestDto(
    TipoReporte Tipo,
    FiltrosReporteDto Filtros,
    FormatoExportacion Formato);
