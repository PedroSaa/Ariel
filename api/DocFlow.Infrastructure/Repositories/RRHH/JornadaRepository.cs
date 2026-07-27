using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories.RRHH;

public class JornadaRepository : IJornadaRepository
{
    private readonly DocFlowDbContext _db;

    public JornadaRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Jornada jornada, CancellationToken cancellationToken = default)
    {
        _db.Jornadas.Add(jornada);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Jornada?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Jornadas
            .Include(j => j.Bloques)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Jornada> Items, int TotalCount)> GetListAsync(
        JornadaFilters filters,
        CancellationToken cancellationToken = default)
    {
        var page = filters.Page <= 0 ? 1 : filters.Page;
        var pageSize = filters.PageSize <= 0 ? 20 : filters.PageSize;

        var query = _db.Jornadas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.Nombre))
            query = query.Where(j => j.Nombre.ToLower().Contains(filters.Nombre.Trim().ToLower()));

        if (filters.SoloActivas.HasValue)
            query = query.Where(j => j.Activa == filters.SoloActivas.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(j => j.Nombre)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(j => j.Bloques)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveAsync(Jornada jornada, CancellationToken cancellationToken = default)
    {
        _db.Jornadas.Update(jornada);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
