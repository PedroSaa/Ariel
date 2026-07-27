using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace DocFlow.Infrastructure.Repositories;

public class OirsRepository : IOirsRepository
{
    private readonly DocFlowDbContext _db;

    public OirsRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
    {
        _db.SolicitudesOirs.Add(solicitud);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<SolicitudOirs?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<SolicitudOirs?> GetByCodigoSeguimientoAsync(
        CodigoSeguimientoOirs codigoSeguimiento,
        CancellationToken cancellationToken = default)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(
                s => s.CodigoSeguimiento != null
                    && s.CodigoSeguimiento.Anio == codigoSeguimiento.Anio
                    && s.CodigoSeguimiento.Secuencia == codigoSeguimiento.Secuencia,
                cancellationToken);
    }

    public async Task<int> GetNextSecuenciaAsync(int anio, CancellationToken cancellationToken = default)
    {
        var maxSecuencia = await _db.SolicitudesOirs
            .Where(s => s.CodigoSeguimiento != null && s.CodigoSeguimiento.Anio == anio)
            .MaxAsync(s => (int?)s.CodigoSeguimiento!.Secuencia, cancellationToken);

        return (maxSecuencia ?? 0) + 1;
    }

    public async Task<(IReadOnlyList<SolicitudOirs> Items, int TotalCount)> GetListAsync(
        OirsQueryFilters filters,
        CancellationToken cancellationToken = default)
    {
        var query = WithIncludes();

        query = ApplyCommonFilters(query, filters.Busqueda, filters.Estado, filters.FechaDesde, filters.FechaHasta);

        return await ApplyPaging(query, filters.Page, filters.PageSize, cancellationToken);
    }

    public async Task<(IReadOnlyList<SolicitudOirs> Items, int TotalCount)> GetOficinaBandejaAsync(
        OirsOficinaFilters filters,
        CancellationToken cancellationToken = default)
    {
        var query = WithIncludes();

        query = ApplyCommonFilters(query, filters.Busqueda, filters.Estado, null, null);

        if (filters.UnidadDestinoId.HasValue)
        {
            var unidadDestino = filters.UnidadDestinoId.Value.ToString();
            query = query.Where(s => s.UnidadDestino == unidadDestino);
        }

        return await ApplyPaging(query, filters.Page, filters.PageSize, cancellationToken);
    }

    public async Task SaveAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
    {
        var exists = await _db.SolicitudesOirs.AnyAsync(s => s.Id == solicitud.Id, cancellationToken);

        if (exists)
            _db.SolicitudesOirs.Update(solicitud);
        else
            _db.SolicitudesOirs.Add(solicitud);

        await _db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<SolicitudOirs> WithIncludes()
        => _db.SolicitudesOirs
            .Include(s => s.Historial)
            .Include(s => s.Respuestas);

    private static IQueryable<SolicitudOirs> ApplyCommonFilters(
        IQueryable<SolicitudOirs> query,
        string? busqueda,
        EstadoOIRS? estado,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta)
    {
        if (estado.HasValue)
            query = query.Where(s => s.Estado == estado.Value);

        if (fechaDesde.HasValue)
        {
            var desde = fechaDesde.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(s => s.CreadoEn >= desde);
        }

        if (fechaHasta.HasValue)
        {
            var hasta = fechaHasta.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            query = query.Where(s => s.CreadoEn <= hasta);
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var texto = busqueda.Trim().ToLowerInvariant();
            var hasTrackingCode = TryParseTrackingCode(busqueda, out var anio, out var secuencia);

            query = query.Where(s =>
                (hasTrackingCode && s.CodigoSeguimiento != null && s.CodigoSeguimiento.Anio == anio && s.CodigoSeguimiento.Secuencia == secuencia)
                || s.Materia.ToLower().Contains(texto)
                || (s.Descripcion != null && s.Descripcion.ToLower().Contains(texto))
                || (s.Solicitante != null && s.Solicitante.Nombre.ToLower().Contains(texto))
                || (s.UnidadDestino != null && s.UnidadDestino.ToLower().Contains(texto)));
        }

        return query.OrderByDescending(s => s.CreadoEn).ThenByDescending(s => s.Id);
    }

    private static bool TryParseTrackingCode(string value, out int anio, out int secuencia)
    {
        anio = default;
        secuencia = default;

        var match = Regex.Match(value.Trim(), @"^OIRS-(?<anio>\d{4})-(?<secuencia>\d{4})$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success)
            return false;

        return int.TryParse(match.Groups["anio"].Value, out anio)
            && int.TryParse(match.Groups["secuencia"].Value, out secuencia);
    }

    private static async Task<(IReadOnlyList<SolicitudOirs> Items, int TotalCount)> ApplyPaging(
        IQueryable<SolicitudOirs> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = page <= 0 ? 1 : page;
        pageSize = pageSize <= 0 ? 20 : pageSize;

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
