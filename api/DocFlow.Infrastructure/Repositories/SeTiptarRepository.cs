using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeTiptarRepository : ISeTiptarRepository
{
    private readonly DocFlowDbContext _db;

    public SeTiptarRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeTiptar>> GetAllAsync()
        => await _db.Set<SeTiptar>()
            .OrderBy(x => x.DFTACCION)
            .ToListAsync();

    public Task<SeTiptar?> GetByIdAsync(string dftaccion)
        => _db.Set<SeTiptar>().FirstOrDefaultAsync(x => x.DFTACCION == dftaccion);

    public Task<bool> ExistsAsync(string dftaccion)
        => _db.Set<SeTiptar>().AnyAsync(x => x.DFTACCION == dftaccion);

    public async Task CreateAsync(SeTiptar seTiptar)
    {
        _db.Set<SeTiptar>().Add(seTiptar);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeTiptar seTiptar)
    {
        _db.Set<SeTiptar>().Update(seTiptar);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeTiptar seTiptar)
    {
        _db.Set<SeTiptar>().Remove(seTiptar);
        await _db.SaveChangesAsync();
    }
}
