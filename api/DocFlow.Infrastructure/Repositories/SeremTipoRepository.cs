using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeremTipoRepository : ISeremTipoRepository
{
    private readonly DocFlowDbContext _db;

    public SeremTipoRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeremTipo>> GetAllAsync()
        => await _db.SeremTipos
            .Include(x => x.Serems)
            .OrderBy(x => x.RemDesc)
            .ToListAsync();

    public async Task<SeremTipo?> GetByIdAsync(string remTipo)
        => await _db.SeremTipos
            .Include(x => x.Serems)
            .FirstOrDefaultAsync(x => x.RemTipo == remTipo);

    public Task<bool> ExistsAsync(string remTipo)
        => _db.SeremTipos.AnyAsync(x => x.RemTipo == remTipo);

    public async Task CreateAsync(SeremTipo tipo)
    {
        _db.SeremTipos.Add(tipo);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeremTipo tipo)
    {
        _db.SeremTipos.Update(tipo);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeremTipo tipo)
    {
        _db.SeremTipos.Remove(tipo);
        await _db.SaveChangesAsync();
    }
}
