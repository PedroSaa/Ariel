using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeCorforRepository
{
    Task<IReadOnlyList<SeCorfor>> GetAllAsync();
    Task<SeCorfor?> GetByIdAsync(string corrTip);
    Task<bool> ExistsAsync(string corrTip);
    Task CreateAsync(SeCorfor seCorfor);
    Task UpdateAsync(SeCorfor seCorfor);
    Task DeleteAsync(SeCorfor seCorfor);
}
