using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class SeFormaEnvioRepository : ISeFormaEnvioRepository
{
    private readonly DocFlowDbContext _db;

    public SeFormaEnvioRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<SeFormaEnvio>> GetAllAsync()
        => await _db.Set<SeFormaEnvio>()
            .OrderBy(x => x.FormaEnvio)
            .ToListAsync();

    public Task<SeFormaEnvio?> GetByIdAsync(short idFormaEnvio)
        => _db.Set<SeFormaEnvio>().FirstOrDefaultAsync(x => x.IdFormaEnvio == idFormaEnvio);

    public Task<bool> ExistsAsync(short idFormaEnvio)
        => _db.Set<SeFormaEnvio>().AnyAsync(x => x.IdFormaEnvio == idFormaEnvio);

    public async Task CreateAsync(SeFormaEnvio formaEnvio)
    {
        _db.Set<SeFormaEnvio>().Add(formaEnvio);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SeFormaEnvio formaEnvio)
    {
        _db.Set<SeFormaEnvio>().Update(formaEnvio);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(SeFormaEnvio formaEnvio)
    {
        _db.Set<SeFormaEnvio>().Remove(formaEnvio);
        await _db.SaveChangesAsync();
    }
}
