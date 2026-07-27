using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeremTipoRepository
{
    Task<IReadOnlyList<SeremTipo>> GetAllAsync();
    Task<SeremTipo?> GetByIdAsync(string remTipo);
    Task<bool> ExistsAsync(string remTipo);
    Task CreateAsync(SeremTipo tipo);
    Task UpdateAsync(SeremTipo tipo);
    Task DeleteAsync(SeremTipo tipo);
}
