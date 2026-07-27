using System.Text.Json;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DocFlow.Application.Reportes.Commands.DescargarReporte;

/// <summary>
/// Loads an existing report, re-queries data with the same filters,
/// and generates the export file bytes via the corresponding IReportGenerator.
/// </summary>
public record DescargarReporteCommand(
    Guid ReporteId,
    FormatoExportacion Formato
) : IRequest<byte[]>;

// ── Validator ───────────────────────────────────────────────────────────────

public class DescargarReporteValidator : AbstractValidator<DescargarReporteCommand>
{
    public DescargarReporteValidator()
    {
        RuleFor(x => x.ReporteId).NotEmpty();
        RuleFor(x => x.Formato).IsInEnum()
            .Must(f => f == FormatoExportacion.Excel || f == FormatoExportacion.PDF)
            .WithMessage("El formato de descarga debe ser Excel o PDF.");
    }
}

// ── Handler ─────────────────────────────────────────────────────────────────

public class DescargarReporteCommandHandler : IRequestHandler<DescargarReporteCommand, byte[]>
{
    private readonly IReporteRepository _reporteRepo;
    private readonly IReporteQueryService _queryService;
    private readonly IServiceProvider _serviceProvider;

    public DescargarReporteCommandHandler(
        IReporteRepository reporteRepo,
        IReporteQueryService queryService,
        IServiceProvider serviceProvider)
    {
        _reporteRepo = reporteRepo;
        _queryService = queryService;
        _serviceProvider = serviceProvider;
    }

    public async Task<byte[]> Handle(DescargarReporteCommand cmd, CancellationToken ct)
    {
        var reporte = await _reporteRepo.GetByIdAsync(cmd.ReporteId, ct)
            ?? throw new KeyNotFoundException($"Reporte {cmd.ReporteId} no encontrado.");

        var filtros = JsonSerializer.Deserialize<FiltrosReporte>(reporte.Filtros)
            ?? new FiltrosReporte();

        var datos = await _queryService.QueryAsync(reporte.Tipo, filtros, ct);

        var generator = _serviceProvider.GetRequiredKeyedService<IReportGenerator>(
            cmd.Formato.ToString());

        var columns = datos.Count > 0
            ? datos[0].Keys.ToList()
            : new List<string>();

        var meta = new ReportExportMetadata
        {
            Title = $"Reporte {reporte.Tipo}",
            GeneratedAt = DateTime.UtcNow,
            FilterSummary = BuildFilterSummary(filtros),
            ColumnDefinitions = columns,
        };

        return await generator.GenerateAsync(datos, meta);
    }

    private static string BuildFilterSummary(FiltrosReporte filtros)
    {
        var parts = new List<string>();
        if (filtros.CorrelativoInicio.HasValue)
            parts.Add($"Correlativo desde {filtros.CorrelativoInicio.Value}");
        if (filtros.CorrelativoFin.HasValue)
            parts.Add($"hasta {filtros.CorrelativoFin.Value}");
        if (filtros.FechaInicio.HasValue)
            parts.Add($"desde {filtros.FechaInicio.Value:yyyy-MM-dd}");
        if (filtros.FechaFin.HasValue)
            parts.Add($"hasta {filtros.FechaFin.Value:yyyy-MM-dd}");
        if (filtros.FormatoDocumento.HasValue)
            parts.Add($"formato {filtros.FormatoDocumento.Value}");
        return parts.Count > 0 ? string.Join(", ", parts) : "Sin filtros";
    }
}
