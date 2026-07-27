using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IConfiguracionRepository
{
    Task<IReadOnlyList<ConfiguracionSistema>> GetAllAsync();
    Task<ConfiguracionSistema?> GetByClaveAsync(string clave);
    Task UpsertAsync(ConfiguracionSistema config);
}
