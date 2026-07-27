using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeremRepository
{
    Task<IReadOnlyList<Serem>> GetAllAsync(string? remTipo = null);
    Task<Serem?> GetByIdAsync(string remCod);
    Task<bool> ExistsAsync(string remCod);
    Task CreateAsync(Serem serem);
    Task UpdateAsync(Serem serem);
    Task DeleteAsync(Serem serem);
}
