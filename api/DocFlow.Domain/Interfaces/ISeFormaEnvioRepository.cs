using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeFormaEnvioRepository
{
    Task<IReadOnlyList<SeFormaEnvio>> GetAllAsync();
    Task<SeFormaEnvio?> GetByIdAsync(short idFormaEnvio);
    Task<bool> ExistsAsync(short idFormaEnvio);
    Task CreateAsync(SeFormaEnvio formaEnvio);
    Task UpdateAsync(SeFormaEnvio formaEnvio);
    Task DeleteAsync(SeFormaEnvio formaEnvio);
}
