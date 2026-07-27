using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class RespaldoRepository : IRespaldoRepository
{
    private readonly DocFlowDbContext _db;

    public RespaldoRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<Respaldo>> GetAllAsync()
        => await _db.Respaldos
            .OrderByDescending(r => r.FechaCreacion)
            .ToListAsync();

    public async Task<Respaldo?> GetByIdAsync(Guid id)
        => await _db.Respaldos.FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(Respaldo respaldo)
    {
        _db.Respaldos.Add(respaldo);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Respaldo respaldo)
    {
        _db.Respaldos.Update(respaldo);
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Respaldo>> GetExpiredAsync(int maxRetained, DateTime retentionCutoff)
    {
        var all = await _db.Respaldos
            .Where(r => r.Estado == EstadoRespaldo.Completado)
            .OrderByDescending(r => r.FechaCreacion)
            .ToListAsync();

        return all
            .Skip(maxRetained)
            .Concat(all.Where(r => r.FechaCreacion < retentionCutoff))
            .Distinct()
            .ToList();
    }

    public async Task DeleteRangeAsync(IEnumerable<Respaldo> items)
    {
        _db.Respaldos.RemoveRange(items);
        await _db.SaveChangesAsync();
    }

    public async Task<RespaldoConfig?> GetRespaldoConfigAsync()
        => await _db.RespaldosConfig.FirstOrDefaultAsync();

    public async Task UpsertRespaldoConfigAsync(RespaldoConfig config)
    {
        var existing = await _db.RespaldosConfig.FirstOrDefaultAsync();
        if (existing is not null)
        {
            _db.Entry(existing).CurrentValues.SetValues(config);
        }
        else
        {
            _db.RespaldosConfig.Add(config);
        }
        await _db.SaveChangesAsync();
    }

    public async Task<Respaldo?> GetLastBackupAsync()
        => await _db.Respaldos
            .OrderByDescending(r => r.FechaCreacion)
            .FirstOrDefaultAsync();
}
