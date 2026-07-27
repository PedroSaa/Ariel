using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IPermisoRepository
{
    Task<IReadOnlyList<Permiso>> GetAllAsync();
    Task<Permiso?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Permiso>> GetByRolIdAsync(Guid rolId);
    Task UpdateRolPermisosAsync(Guid rolId, IEnumerable<Guid> permisoIds);
}
