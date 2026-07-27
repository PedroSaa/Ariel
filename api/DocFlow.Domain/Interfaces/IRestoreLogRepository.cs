using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IRestoreLogRepository
{
    Task<IReadOnlyList<RestoreLog>> GetAllAsync();
    Task<RestoreLog?> GetByIdAsync(Guid id);
    Task AddAsync(RestoreLog log);
    Task UpdateAsync(RestoreLog log);
}
