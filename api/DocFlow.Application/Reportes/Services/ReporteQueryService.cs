using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Application.Reportes.Services;

/// <summary>
/// Builds dynamic IQueryable{Documento} queries with conditional .Where() clauses per filter.
/// Handles all 5 report types: Correlativo, RangoFechas, DespachoInterno, DiarioMensual, NoRecibidos.
/// </summary>
public class ReporteQueryService : IReporteQueryService
{
    private readonly IReportDataContext _db;

    public ReporteQueryService(IReportDataContext db) => _db = db;

    public async Task<IReadOnlyList<Dictionary<string, object>>> QueryAsync(
        TipoReporte tipo,
        FiltrosReporte filtros,
        CancellationToken ct = default)
    {
        return tipo switch
        {
            TipoReporte.Correlativo => await QueryCorrelativo(filtros, ct),
            TipoReporte.RangoFechas => await QueryRangoFechas(filtros, ct),
            TipoReporte.DespachoInterno => await QueryDespachoInterno(filtros, ct),
            TipoReporte.DiarioMensual => await QueryDiarioMensual(filtros, ct),
            TipoReporte.NoRecibidos => await QueryNoRecibidos(filtros, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de reporte no soportado.")
        };
    }

    // ── Correlativo ─────────────────────────────────────────────────────────

    private async Task<IReadOnlyList<Dictionary<string, object>>> QueryCorrelativo(
        FiltrosReporte filtros, CancellationToken ct)
    {
        var query = _db.Documentos.AsQueryable();

        if (filtros.CorrelativoInicio.HasValue)
            query = query.Where(d => d.Correlativo >= filtros.CorrelativoInicio.Value);
        if (filtros.CorrelativoFin.HasValue)
            query = query.Where(d => d.Correlativo <= filtros.CorrelativoFin.Value);
        query = ApplyFechaInicio(query, filtros);
        query = ApplyFechaFin(query, filtros);
        if (filtros.FormatoDocumento.HasValue)
            query = query.Where(d => d.Formato == filtros.FormatoDocumento.Value);

        var results = await query
            .OrderBy(d => d.Correlativo)
            .Take(1000)
            .Select(d => new
            {
                d.Correlativo,
                d.Numero,
                d.FechaDocumento,
                d.Formato,
                d.Remitente,
                d.Materia,
                d.Estado
            })
            .ToListAsync(ct);

        return results.Select(r => new Dictionary<string, object>
        {
            ["Correlativo"] = r.Correlativo,
            ["Numero"] = r.Numero,
            ["FechaDocumento"] = r.FechaDocumento.ToString("yyyy-MM-dd"),
            ["Formato"] = r.Formato.ToString(),
            ["Remitente"] = r.Remitente,
            ["Materia"] = r.Materia,
            ["Estado"] = r.Estado.ToString()
        }).ToList();
    }

    // ── RangoFechas ─────────────────────────────────────────────────────────

    private async Task<IReadOnlyList<Dictionary<string, object>>> QueryRangoFechas(
        FiltrosReporte filtros, CancellationToken ct)
    {
        var query = _db.Documentos.AsQueryable();
        query = ApplyFechaInicio(query, filtros);
        query = ApplyFechaFin(query, filtros);
        if (filtros.FormatoDocumento.HasValue)
            query = query.Where(d => d.Formato == filtros.FormatoDocumento.Value);

        var results = await query
            .GroupBy(d => d.FechaDocumento)
            .Select(g => new
            {
                Fecha = g.Key,
                Cantidad = g.Count()
            })
            .OrderBy(r => r.Fecha)
            .Take(1000)
            .ToListAsync(ct);

        return results.Select(r => new Dictionary<string, object>
        {
            ["Fecha"] = r.Fecha.ToString("yyyy-MM-dd"),
            ["Cantidad"] = r.Cantidad
        }).ToList();
    }

    // ── DespachoInterno ─────────────────────────────────────────────────────

    private async Task<IReadOnlyList<Dictionary<string, object>>> QueryDespachoInterno(
        FiltrosReporte filtros, CancellationToken ct)
    {
        var query = _db.Documentos
            .Where(d => d.DepartamentoDestinoId != null);

        if (filtros.DepartamentoId.HasValue)
            query = query.Where(d => d.DepartamentoDestinoId == filtros.DepartamentoId.Value);
        query = ApplyFechaInicio(query, filtros);
        query = ApplyFechaFin(query, filtros);

        var results = await query
            .GroupBy(d => new { d.DepartamentoDestinoId, Nombre = d.DepartamentoDestino!.Nombre })
            .Select(g => new
            {
                Departamento = g.Key.Nombre,
                CantidadDocumentos = g.Count(),
                EnTramite = g.Count(d =>
                    d.Estado == EstadoDocumento.Pendiente ||
                    d.Estado == EstadoDocumento.Recibido ||
                    d.Estado == EstadoDocumento.EnProceso),
                Finalizados = g.Count(d =>
                    d.Estado == EstadoDocumento.Firmado ||
                    d.Estado == EstadoDocumento.Despachado ||
                    d.Estado == EstadoDocumento.Archivado ||
                    d.Estado == EstadoDocumento.Cerrado ||
                    d.Estado == EstadoDocumento.Anulado)
            })
            .Take(1000)
            .ToListAsync(ct);

        return results.Select(r => new Dictionary<string, object>
        {
            ["Departamento"] = r.Departamento,
            ["CantidadDocumentos"] = r.CantidadDocumentos,
            ["EnTramite"] = r.EnTramite,
            ["Finalizados"] = r.Finalizados
        }).ToList();
    }

    // ── DiarioMensual ───────────────────────────────────────────────────────

    private async Task<IReadOnlyList<Dictionary<string, object>>> QueryDiarioMensual(
        FiltrosReporte filtros, CancellationToken ct)
    {
        var query = _db.Documentos.AsQueryable();
        query = ApplyFechaInicio(query, filtros);
        query = ApplyFechaFin(query, filtros);

        var results = await query
            .GroupBy(d => new { d.FechaDocumento, d.Formato })
            .Select(g => new
            {
                Fecha = g.Key.FechaDocumento,
                Formato = g.Key.Formato,
                Cantidad = g.Count()
            })
            .OrderBy(r => r.Fecha)
            .ThenBy(r => r.Formato)
            .Take(1000)
            .ToListAsync(ct);

        return results.Select(r => new Dictionary<string, object>
        {
            ["Fecha"] = r.Fecha.ToString("yyyy-MM-dd"),
            ["Formato"] = r.Formato.ToString(),
            ["Cantidad"] = r.Cantidad
        }).ToList();
    }

    // ── NoRecibidos ─────────────────────────────────────────────────────────

    private async Task<IReadOnlyList<Dictionary<string, object>>> QueryNoRecibidos(
        FiltrosReporte filtros, CancellationToken ct)
    {
        var recibidosIds = _db.Movimientos
            .Where(m => m.Accion == "Recibir")
            .Select(m => m.DocumentoId)
            .Distinct();

        var query = _db.Documentos
            .Where(d => d.Estado == EstadoDocumento.Pendiente)
            .Where(d => !recibidosIds.Contains(d.Id));

        if (filtros.DepartamentoId.HasValue)
            query = query.Where(d => d.DepartamentoDestinoId == filtros.DepartamentoId.Value);
        query = ApplyFechaInicio(query, filtros);
        query = ApplyFechaFin(query, filtros);

        var now = DateTime.UtcNow;
        var results = await query
            .Take(1000)
            .Select(d => new
            {
                d.Correlativo,
                d.Numero,
                d.FechaDocumento,
                d.Formato,
                d.Remitente,
                d.Materia,
                d.CreadoEn
            })
            .ToListAsync(ct);

        return results.Select(r => new Dictionary<string, object>
        {
            ["Correlativo"] = r.Correlativo,
            ["Numero"] = r.Numero,
            ["FechaDocumento"] = r.FechaDocumento.ToString("yyyy-MM-dd"),
            ["Formato"] = r.Formato.ToString(),
            ["Remitente"] = r.Remitente,
            ["Materia"] = r.Materia,
            ["DiasPendiente"] = (now - r.CreadoEn).Days
        }).ToList();
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static IQueryable<Documento> ApplyFechaInicio(
        IQueryable<Documento> query, FiltrosReporte filtros)
    {
        if (filtros.FechaInicio.HasValue)
        {
            var date = DateOnly.FromDateTime(filtros.FechaInicio.Value);
            return query.Where(d => d.FechaDocumento >= date);
        }
        return query;
    }

    private static IQueryable<Documento> ApplyFechaFin(
        IQueryable<Documento> query, FiltrosReporte filtros)
    {
        if (filtros.FechaFin.HasValue)
        {
            var date = DateOnly.FromDateTime(filtros.FechaFin.Value);
            return query.Where(d => d.FechaDocumento <= date);
        }
        return query;
    }
}
