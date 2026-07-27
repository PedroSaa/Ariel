using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeFordocRepository
{
    Task<IReadOnlyList<SeFordoc>> GetAllAsync();
    Task<SeFordoc?> GetByIdAsync(short tipoCod);
    Task<bool> ExistsAsync(short tipoCod);
    Task CreateAsync(SeFordoc seFordoc);
    Task UpdateAsync(SeFordoc seFordoc);
    Task DeleteAsync(SeFordoc seFordoc);
}
