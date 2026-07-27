using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeTiptarRepository
{
    Task<IReadOnlyList<SeTiptar>> GetAllAsync();
    Task<SeTiptar?> GetByIdAsync(string dftaccion);
    Task<bool> ExistsAsync(string dftaccion);
    Task CreateAsync(SeTiptar seTiptar);
    Task UpdateAsync(SeTiptar seTiptar);
    Task DeleteAsync(SeTiptar seTiptar);
}
