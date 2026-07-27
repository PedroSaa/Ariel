using System.Text.Json;
using DocFlow.Application.Documentos.Interfaces;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DocFlow.Application.Reportes.Commands.GenerarReporte;

/// <summary>
/// Command to generate a new report: executes query via IReporteQueryService,
/// persists the Reporte entity, and optionally generates an export file.
/// </summary>
public record GenerarReporteCommand(
    TipoReporte Tipo,
    FiltrosReporteDto Filtros,
    FormatoExportacion Formato,
    Guid GeneradoPorId
) : IRequest<ReporteDto>;

// ── Validator ───────────────────────────────────────────────────────────────

public class GenerarReporteValidator : AbstractValidator<GenerarReporteCommand>
{
    public GenerarReporteValidator()
    {
        RuleFor(x => x.Filtros).NotNull();
        RuleFor(x => x.GeneradoPorId).NotEmpty();

        // REQ-RPT-09a: at least one filter required
        RuleFor(x => x.Filtros)
            .Must(f => f != null && f.HasAnyFilter())
            .WithMessage("Debe especificar al menos un filtro.");

        // REQ-RPT-09c: fechaInicio ≤ fechaFin
        RuleFor(x => x)
            .Must(x => !x.Filtros.FechaInicio.HasValue
                    || !x.Filtros.FechaFin.HasValue
                    || x.Filtros.FechaInicio.Value <= x.Filtros.FechaFin.Value)
            .WithMessage("La fecha de inicio debe ser menor o igual a la fecha de fin.");

        // REQ-RPT-09b: date range ≤ 365 days
        RuleFor(x => x)
            .Must(x => !x.Filtros.FechaInicio.HasValue
                    || !x.Filtros.FechaFin.HasValue
                    || (x.Filtros.FechaFin.Value - x.Filtros.FechaInicio.Value).TotalDays <= 365)
            .WithMessage("El rango de fechas no puede superar los 365 días.");
    }
}

// ── Handler ─────────────────────────────────────────────────────────────────

public class GenerarReporteCommandHandler : IRequestHandler<GenerarReporteCommand, ReporteDto>
{
    private readonly IReporteQueryService _queryService;
    private readonly IReporteRepository _reporteRepo;
    private readonly IServiceProvider _serviceProvider;

    public GenerarReporteCommandHandler(
        IReporteQueryService queryService,
        IReporteRepository reporteRepo,
        IServiceProvider serviceProvider)
    {
        _queryService = queryService;
        _reporteRepo = reporteRepo;
        _serviceProvider = serviceProvider;
    }

    public async Task<ReporteDto> Handle(GenerarReporteCommand cmd, CancellationToken ct)
    {
        var filtros = MapToDomain(cmd.Filtros);

        var datos = await _queryService.QueryAsync(cmd.Tipo, filtros, ct);

        var filtrosJson = JsonSerializer.Serialize(filtros);

        var reporte = Reporte.Crear(
            Guid.NewGuid(),
            cmd.Tipo,
            filtrosJson,
            cmd.GeneradoPorId,
            cmd.Formato);

        if (cmd.Formato != FormatoExportacion.Pantalla)
        {
            var generator = _serviceProvider.GetRequiredKeyedService<IReportGenerator>(
                cmd.Formato.ToString());
            var meta = BuildMetadata(cmd.Tipo, filtros, datos);
            var bytes = await generator.GenerateAsync(datos, meta);

            var dir = Path.Combine(Path.GetTempPath(), "docflow-reports");
            Directory.CreateDirectory(dir);
            var ext = cmd.Formato == FormatoExportacion.Excel ? "xlsx" : "pdf";
            var filePath = Path.Combine(dir, $"{reporte.Id}.{ext}");
            await File.WriteAllBytesAsync(filePath, bytes, ct);
            reporte.SetArchivoRuta(filePath);
        }

        await _reporteRepo.AddAsync(reporte);

        return MapToDto(reporte, cmd.Formato == FormatoExportacion.Pantalla ? datos : null);
    }

    // ── Mappers ──────────────────────────────────────────────────────────

    private static FiltrosReporte MapToDomain(FiltrosReporteDto dto) => new()
    {
        FechaInicio = dto.FechaInicio,
        FechaFin = dto.FechaFin,
        FormatoDocumento = dto.FormatoDocumento,
        DepartamentoId = dto.DepartamentoId,
        CorrelativoInicio = dto.CorrelativoInicio,
        CorrelativoFin = dto.CorrelativoFin,
    };

    private static ReporteDto MapToDto(Reporte entity, IReadOnlyList<Dictionary<string, object>>? datos) =>
        new(
            entity.Id,
            entity.Tipo.ToString(),
            entity.Filtros,
            entity.FechaGeneracion,
            entity.GeneradoPorId,
            entity.FormatoExportacion.ToString(),
            entity.ArchivoRuta,
            datos);

    private static ReportExportMetadata BuildMetadata(
        TipoReporte tipo,
        FiltrosReporte filtros,
        IReadOnlyList<Dictionary<string, object>> datos)
    {
        var columns = datos.Count > 0
            ? datos[0].Keys.ToList()
            : [];
        return new ReportExportMetadata
        {
            Title = $"Reporte {tipo}",
            GeneratedAt = DateTime.UtcNow,
            FilterSummary = BuildFilterSummary(filtros),
            ColumnDefinitions = columns,
        };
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
