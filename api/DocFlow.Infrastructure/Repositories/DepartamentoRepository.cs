using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class DepartamentoRepository : IDepartamentoRepository
{
    private readonly DocFlowDbContext _db;

    public DepartamentoRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<Departamento>> GetAllAsync(bool? activo)
    {
        var query = _db.Departamentos.Include(d => d.Usuarios).AsQueryable();

        if (activo.HasValue)
            query = query.Where(d => d.Activo == activo.Value);

        return await query.OrderBy(d => d.Nombre).ToListAsync();
    }

    public async Task<Departamento?> GetByIdAsync(Guid id)
        => await _db.Departamentos
            .Include(d => d.Usuarios)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task CreateAsync(Departamento dep)
    {
        _db.Departamentos.Add(dep);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Departamento dep)
    {
        _db.Departamentos.Update(dep);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNombreAsync(string nombre)
    {
        var normalized = nombre.Trim().ToUpper();
        return await _db.Departamentos.AnyAsync(d => d.Nombre.ToUpper() == normalized);
    }

    public async Task<bool> ExistsByCodigoAsync(string codigo)
    {
        var normalized = codigo.Trim().ToUpper();
        return await _db.Departamentos.AnyAsync(d => d.Codigo.ToUpper() == normalized);
    }

    public async Task DeleteAsync(Departamento dep)
    {
        _db.Departamentos.Remove(dep);
        await _db.SaveChangesAsync();
    }
}
