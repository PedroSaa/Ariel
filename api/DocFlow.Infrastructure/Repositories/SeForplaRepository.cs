using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeForplaRepository : ISeForplaRepository
{
    private readonly DocFlowDbContext _db;

    public SeForplaRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeForpla>> GetAllAsync()
        => await _db.Set<SeForpla>()
            .OrderBy(x => x.NomForm)
            .ToListAsync();

    public Task<SeForpla?> GetByIdAsync(string codForm)
        => _db.Set<SeForpla>().FirstOrDefaultAsync(x => x.CodForm == codForm);

    public Task<bool> ExistsAsync(string codForm)
        => _db.Set<SeForpla>().AnyAsync(x => x.CodForm == codForm);

    public async Task CreateAsync(SeForpla seForpla)
    {
        _db.Set<SeForpla>().Add(seForpla);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeForpla seForpla)
    {
        _db.Set<SeForpla>().Update(seForpla);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeForpla seForpla)
    {
        _db.Set<SeForpla>().Remove(seForpla);
        await _db.SaveChangesAsync();
    }
}
