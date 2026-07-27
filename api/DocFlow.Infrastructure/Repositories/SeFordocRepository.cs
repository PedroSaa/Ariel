using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeFordocRepository : ISeFordocRepository
{
    private readonly DocFlowDbContext _db;

    public SeFordocRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeFordoc>> GetAllAsync()
        => await _db.Set<SeFordoc>()
            .OrderBy(x => x.TipoDesc)
            .ToListAsync();

    public Task<SeFordoc?> GetByIdAsync(short tipoCod)
        => _db.Set<SeFordoc>().FirstOrDefaultAsync(x => x.TipoCod == tipoCod);

    public Task<bool> ExistsAsync(short tipoCod)
        => _db.Set<SeFordoc>().AnyAsync(x => x.TipoCod == tipoCod);

    public async Task CreateAsync(SeFordoc seFordoc)
    {
        _db.Set<SeFordoc>().Add(seFordoc);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeFordoc seFordoc)
    {
        _db.Set<SeFordoc>().Update(seFordoc);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeFordoc seFordoc)
    {
        _db.Set<SeFordoc>().Remove(seFordoc);
        await _db.SaveChangesAsync();
    }
}
