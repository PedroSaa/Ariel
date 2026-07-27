using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class RolRepository : IRolRepository
{
    private readonly DocFlowDbContext _db;

    public RolRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<Rol>> GetAllAsync()
        => await _db.Set<Rol>().OrderBy(r => r.Nombre).ToListAsync();

    public async Task<Rol?> GetByIdAsync(Guid id)
        => await _db.Set<Rol>().FindAsync(id);

    public async Task<Rol?> GetByNombreAsync(string nombre)
        => await _db.Set<Rol>().FirstOrDefaultAsync(r => r.Nombre == nombre);

    public async Task CreateAsync(Rol rol)
    {
        await _db.Set<Rol>().AddAsync(rol);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Rol rol)
    {
        _db.Set<Rol>().Update(rol);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNombreAsync(string nombre)
        => await _db.Set<Rol>().AnyAsync(r => r.Nombre == nombre);

    public async Task<Rol?> GetByIdWithUsuariosAsync(Guid id)
        => await _db.Set<Rol>()
            .Include(r => r.Usuarios)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Rol?> GetByIdWithPermisosAsync(Guid id)
        => await _db.Set<Rol>()
            .Include(r => r.RolPermisos)
            .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IReadOnlyList<Rol>> GetAllWithPermisosAsync()
        => await _db.Set<Rol>()
            .Include(r => r.RolPermisos)
            .ThenInclude(rp => rp.Permiso)
            .OrderBy(r => r.Nombre)
            .ToListAsync();

    public async Task DeleteAsync(Rol rol)
    {
        _db.Set<Rol>().Remove(rol);
        await _db.SaveChangesAsync();
    }
}
