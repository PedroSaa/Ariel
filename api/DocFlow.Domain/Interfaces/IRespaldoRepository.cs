using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IRespaldoRepository
{
    Task<IReadOnlyList<Respaldo>> GetAllAsync();
    Task<Respaldo?> GetByIdAsync(Guid id);
    Task AddAsync(Respaldo respaldo);
    Task UpdateAsync(Respaldo respaldo);
    Task<IReadOnlyList<Respaldo>> GetExpiredAsync(int maxRetained, DateTime retentionCutoff);
    Task DeleteRangeAsync(IEnumerable<Respaldo> items);

    // Config
    Task<RespaldoConfig?> GetRespaldoConfigAsync();
    Task UpsertRespaldoConfigAsync(RespaldoConfig config);
    Task<Respaldo?> GetLastBackupAsync();
}
