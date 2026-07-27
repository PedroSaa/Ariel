using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISePersonalRepository
{
    Task<SePersonal?> GetByRutAsync(string rut, CancellationToken ct = default);
    Task<SePersonal?> GetByCorreoAsync(string correo, CancellationToken ct = default);
    Task<SePersonal?> GetByUsucodAsync(string usucod, CancellationToken ct = default);
    Task CreateAsync(SePersonal personal, CancellationToken ct = default);
    Task UpdateAsync(SePersonal personal, CancellationToken ct = default);
}
