using DocFlow.Application.RRHH.Services;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories.RRHH;

public class AsignacionJornadaRepository : IAsignacionJornadaRepository
{
    private readonly DocFlowDbContext _db;

    public AsignacionJornadaRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default)
    {
        _db.AsignacionesJornada.Add(asignacion);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<AsignacionJornada?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.AsignacionesJornada
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<AsignacionJornada>> GetByDestinoAsync(
        NivelAsignacionJornada nivel,
        Guid destinoId,
        CancellationToken cancellationToken = default)
    {
        return await _db.AsignacionesJornada
            .AsNoTracking()
            .Where(a => a.Nivel == nivel && a.DestinoId == destinoId)
            .OrderByDescending(a => a.FechaDesde)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AsignacionJornada>> GetSolapadasAsync(
        NivelAsignacionJornada nivel,
        Guid destinoId,
        DateOnly desde,
        DateOnly? hasta,
        Guid? exceptId,
        CancellationToken cancellationToken = default)
    {
        // Overlap condition (Allen's interval overlap):
        //   existing.FechaDesde <= newHasta  AND  (existing.FechaHasta is null OR existing.FechaHasta >= newDesde)
        // When newHasta is null it is treated as DateOnly.MaxValue.
        var hastaEfectiva = hasta ?? DateOnly.MaxValue;

        var query = _db.AsignacionesJornada
            .AsNoTracking()
            .Where(a => a.Nivel == nivel
                     && a.DestinoId == destinoId
                     && a.FechaDesde <= hastaEfectiva
                     && (a.FechaHasta == null || a.FechaHasta >= desde));

        if (exceptId.HasValue)
            query = query.Where(a => a.Id != exceptId.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<AsignacionJornada> Items, int TotalCount)> GetListAsync(
        AsignacionJornadaFilters filters,
        CancellationToken cancellationToken = default)
    {
        var page = filters.Page <= 0 ? 1 : filters.Page;
        var pageSize = filters.PageSize <= 0 ? 20 : filters.PageSize;

        var query = _db.AsignacionesJornada.AsQueryable();

        if (filters.Nivel.HasValue)
            query = query.Where(a => a.Nivel == filters.Nivel.Value);

        if (filters.DestinoId.HasValue)
            query = query.Where(a => a.DestinoId == filters.DestinoId.Value);

        if (filters.JornadaId.HasValue)
            query = query.Where(a => a.JornadaId == filters.JornadaId.Value);

        if (filters.SoloVigentes == true)
        {
            var fecha = filters.FechaReferencia ?? JornadaTimeZone.Today();
            query = query.Where(a => a.FechaDesde <= fecha
                                  && (a.FechaHasta == null || a.FechaHasta >= fecha));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.FechaDesde)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default)
    {
        _db.AsignacionesJornada.Update(asignacion);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(AsignacionJornada asignacion, CancellationToken cancellationToken = default)
    {
        _db.AsignacionesJornada.Remove(asignacion);
        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AsignacionJornada?> GetAsignacionAplicableAsync(
        Guid trabajadorId,
        Guid departamentoId,
        DateOnly fecha,
        CancellationToken cancellationToken = default)
    {
        // (1) Active Trabajador-level assignment wins
        var trabajadorAsig = await _db.AsignacionesJornada
            .AsNoTracking()
            .Where(a => a.Nivel == NivelAsignacionJornada.Trabajador
                     && a.DestinoId == trabajadorId
                     && a.FechaDesde <= fecha
                     && (a.FechaHasta == null || a.FechaHasta >= fecha))
            .OrderByDescending(a => a.FechaDesde)
            .FirstOrDefaultAsync(cancellationToken);

        if (trabajadorAsig is not null)
            return trabajadorAsig;

        // (2) Fallback: active Departamento-level assignment
        return await _db.AsignacionesJornada
            .AsNoTracking()
            .Where(a => a.Nivel == NivelAsignacionJornada.Departamento
                     && a.DestinoId == departamentoId
                     && a.FechaDesde <= fecha
                     && (a.FechaHasta == null || a.FechaHasta >= fecha))
            .OrderByDescending(a => a.FechaDesde)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
