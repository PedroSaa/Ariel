using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IRolRepository
{
    Task<IReadOnlyList<Rol>> GetAllAsync();
    Task<Rol?> GetByIdAsync(Guid id);
    Task<Rol?> GetByNombreAsync(string nombre);
    Task CreateAsync(Rol rol);
    Task UpdateAsync(Rol rol);
    Task<bool> ExistsByNombreAsync(string nombre);

    Task<Rol?> GetByIdWithUsuariosAsync(Guid id);
    Task<Rol?> GetByIdWithPermisosAsync(Guid id);

    /// <summary>
    /// Returns all roles including their associated permissions.
    /// Used by the list endpoint to display permissions for every role.
    /// </summary>
    Task<IReadOnlyList<Rol>> GetAllWithPermisosAsync();

    Task DeleteAsync(Rol rol);
}
