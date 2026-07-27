using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeClasegRepository
{
    Task<IReadOnlyList<SeClaseg>> GetAllAsync();
    Task<SeClaseg?> GetByIdAsync(short dfClasif);
    Task<bool> ExistsAsync(short dfClasif);
    Task CreateAsync(SeClaseg seClaseg);
    Task UpdateAsync(SeClaseg seClaseg);
    Task DeleteAsync(SeClaseg seClaseg);
}
