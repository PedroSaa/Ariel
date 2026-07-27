using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class HorasExtraRepository : IHorasExtraRepository
{
    private readonly DocFlowDbContext _db;

    public HorasExtraRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(HorasExtra horasExtra, CancellationToken cancellationToken = default)
    {
        _db.HorasExtras.Add(horasExtra);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<HorasExtra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.HorasExtras
            .Include(h => h.Historial)
            .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<HorasExtra> Items, int TotalCount)> GetListAsync(
        HorasExtraFilters filters,
        CancellationToken cancellationToken = default)
    {
        var page = filters.Page <= 0 ? 1 : filters.Page;
        var pageSize = filters.PageSize <= 0 ? 20 : filters.PageSize;

        var query = _db.HorasExtras.AsQueryable();

        if (filters.FuncionarioId.HasValue)
            query = query.Where(h => h.FuncionarioId == filters.FuncionarioId.Value);

        if (filters.Estado.HasValue)
            query = query.Where(h => h.Estado == filters.Estado.Value);

        if (filters.FechaDesde.HasValue)
            query = query.Where(h => h.Fecha >= filters.FechaDesde.Value);

        if (filters.FechaHasta.HasValue)
            query = query.Where(h => h.Fecha <= filters.FechaHasta.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(h => h.CreadoEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(HorasExtra horasExtra, CancellationToken cancellationToken = default)
    {
        _db.HorasExtras.Update(horasExtra);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
