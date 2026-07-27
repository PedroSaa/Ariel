using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeremRepository : ISeremRepository
{
    private readonly DocFlowDbContext _db;

    public SeremRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<Serem>> GetAllAsync(string? remTipo = null)
    {
        var query = _db.Serems
            .Include(x => x.Tipo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(remTipo))
            query = query.Where(x => x.RemTipo == remTipo);

        return await query
            .OrderBy(x => x.RemTipo)
            .ThenBy(x => x.RemNomb)
            .ToListAsync();
    }

    public async Task<Serem?> GetByIdAsync(string remCod)
        => await _db.Serems
            .Include(x => x.Tipo)
            .FirstOrDefaultAsync(x => x.RemCod == remCod);

    public Task<bool> ExistsAsync(string remCod)
        => _db.Serems.AnyAsync(x => x.RemCod == remCod);

    public async Task CreateAsync(Serem serem)
    {
        _db.Serems.Add(serem);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Serem serem)
    {
        _db.Serems.Update(serem);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Serem serem)
    {
        _db.Serems.Remove(serem);
        await _db.SaveChangesAsync();
    }
}
