using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class RestoreLogRepository : IRestoreLogRepository
{
    private readonly DocFlowDbContext _db;

    public RestoreLogRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<RestoreLog>> GetAllAsync()
        => await _db.RestoreLogs
            .OrderByDescending(r => r.FechaInicio)
            .ToListAsync();

    public async Task<RestoreLog?> GetByIdAsync(Guid id)
        => await _db.RestoreLogs.FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(RestoreLog log)
    {
        _db.RestoreLogs.Add(log);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(RestoreLog log)
    {
        _db.RestoreLogs.Update(log);
        await _db.SaveChangesAsync();
    }
}
