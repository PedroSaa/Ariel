using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Usuario?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<Usuario?> GetFirstByRoleAsync(string roleName, CancellationToken ct = default);
    Task<Usuario?> GetByRutAsync(string rut, CancellationToken ct = default);
    Task SaveAsync(Usuario usuario, CancellationToken ct = default);
}
