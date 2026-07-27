using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ISeUsuariRepository
{
    Task<SeUsuari?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SeUsuari?> GetByUsucodAsync(string usucod, CancellationToken ct = default);
    Task<SeUsuari?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<SeUsuari?> GetByCorreoAsync(string correo, CancellationToken ct = default);
    Task<SeUsuari?> GetByRutAsync(string rut, CancellationToken ct = default);
    Task<SeUsuari?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<SeUsuari?> GetFirstByRoleAsync(string roleName, CancellationToken ct = default);
    Task CreateAsync(SeUsuari usuario, CancellationToken ct = default);
    Task UpdateAsync(SeUsuari usuario, CancellationToken ct = default);
}
