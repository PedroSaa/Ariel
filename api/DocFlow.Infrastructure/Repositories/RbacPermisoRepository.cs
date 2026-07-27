using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class RbacPermisoRepository : IPermisoRepository
{
    private readonly DocFlowDbContext _db;

    public RbacPermisoRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<Permiso>> GetAllAsync()
        => await _db.CatalogoPermisos
            .OrderBy(p => p.Grupo)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

    public async Task<Permiso?> GetByIdAsync(Guid id)
        => await _db.CatalogoPermisos.FindAsync(id);

    public async Task<IReadOnlyList<Permiso>> GetByRolIdAsync(Guid rolId)
        => await _db.RolesPermisos
            .Where(rp => rp.RolId == rolId)
            .Include(rp => rp.Permiso)
            .Select(rp => rp.Permiso)
            .OrderBy(p => p.Grupo)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

    public async Task UpdateRolPermisosAsync(Guid rolId, IEnumerable<Guid> permisoIds)
    {
        var existing = await _db.RolesPermisos
            .Where(rp => rp.RolId == rolId)
            .ToListAsync();

        _db.RolesPermisos.RemoveRange(existing);

        var newAssignments = permisoIds
            .Select(pid => new RolPermiso(rolId, pid))
            .ToList();

        await _db.RolesPermisos.AddRangeAsync(newAssignments);
        await _db.SaveChangesAsync();
    }
}
