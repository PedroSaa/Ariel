using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IIntegracionRepository
{
    Task<IReadOnlyList<ConfiguracionIntegracion>> GetAllAsync();
    Task<ConfiguracionIntegracion?> GetByIdAsync(Guid id);
    Task<ConfiguracionIntegracion?> GetByNombreAsync(string nombre);
    Task UpdateAsync(ConfiguracionIntegracion integracion);
}
