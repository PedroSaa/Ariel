using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeCorforRepository : ISeCorforRepository
{
    private readonly DocFlowDbContext _db;

    public SeCorforRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeCorfor>> GetAllAsync()
        => await _db.Set<SeCorfor>()
            .OrderBy(x => x.CorrTip)
            .ToListAsync();

    public Task<SeCorfor?> GetByIdAsync(string corrTip)
        => _db.Set<SeCorfor>().FirstOrDefaultAsync(x => x.CorrTip == corrTip);

    public Task<bool> ExistsAsync(string corrTip)
        => _db.Set<SeCorfor>().AnyAsync(x => x.CorrTip == corrTip);

    public async Task CreateAsync(SeCorfor seCorfor)
    {
        _db.Set<SeCorfor>().Add(seCorfor);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeCorfor seCorfor)
    {
        _db.Set<SeCorfor>().Update(seCorfor);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeCorfor seCorfor)
    {
        _db.Set<SeCorfor>().Remove(seCorfor);
        await _db.SaveChangesAsync();
    }
}
