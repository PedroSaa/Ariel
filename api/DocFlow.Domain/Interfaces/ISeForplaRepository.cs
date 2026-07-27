using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeForplaRepository
{
    Task<IReadOnlyList<SeForpla>> GetAllAsync();
    Task<SeForpla?> GetByIdAsync(string codForm);
    Task<bool> ExistsAsync(string codForm);
    Task CreateAsync(SeForpla seForpla);
    Task UpdateAsync(SeForpla seForpla);
    Task DeleteAsync(SeForpla seForpla);
}
