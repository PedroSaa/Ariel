using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class PermisoRepository : IPermisoRepository
{
    private readonly DocFlowDbContext _db;

    public PermisoRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Permiso permiso, CancellationToken cancellationToken = default)
    {
        _db.Permisos.Add(permiso);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Permiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Permisos
            .Include(p => p.Historial)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Permiso> Items, int TotalCount)> GetListAsync(
        PermisoFilters filters,
        CancellationToken cancellationToken = default)
    {
        var page = filters.Page <= 0 ? 1 : filters.Page;
        var pageSize = filters.PageSize <= 0 ? 20 : filters.PageSize;

        var query = _db.Permisos.AsQueryable();

        if (filters.SolicitanteId.HasValue)
            query = query.Where(p => p.SolicitanteId == filters.SolicitanteId.Value);

        if (filters.Estado.HasValue)
            query = query.Where(p => p.Estado == filters.Estado.Value);

        if (filters.FechaDesde.HasValue)
            query = query.Where(p => p.FechaInicio >= filters.FechaDesde.Value);

        if (filters.FechaHasta.HasValue)
            query = query.Where(p => p.FechaFin <= filters.FechaHasta.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreadoEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(Permiso permiso, CancellationToken cancellationToken = default)
    {
        _db.Permisos.Update(permiso);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
