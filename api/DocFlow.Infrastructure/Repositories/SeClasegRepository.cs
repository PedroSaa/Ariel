using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeClasegRepository : ISeClasegRepository
{
    private readonly DocFlowDbContext _db;

    public SeClasegRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeClaseg>> GetAllAsync()
        => await _db.Set<SeClaseg>()
            .OrderBy(x => x.DFNCLASIF)
            .ToListAsync();

    public Task<SeClaseg?> GetByIdAsync(short dfClasif)
        => _db.Set<SeClaseg>().FirstOrDefaultAsync(x => x.DFClasif == dfClasif);

    public Task<bool> ExistsAsync(short dfClasif)
        => _db.Set<SeClaseg>().AnyAsync(x => x.DFClasif == dfClasif);

    public async Task CreateAsync(SeClaseg seClaseg)
    {
        _db.Set<SeClaseg>().Add(seClaseg);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeClaseg seClaseg)
    {
        _db.Set<SeClaseg>().Update(seClaseg);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeClaseg seClaseg)
    {
        _db.Set<SeClaseg>().Remove(seClaseg);
        await _db.SaveChangesAsync();
    }
}
