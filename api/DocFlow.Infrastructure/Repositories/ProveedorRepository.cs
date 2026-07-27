using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class ProveedorRepository : IProveedorRepository
{
    private readonly DocFlowDbContext _db;

    public ProveedorRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Proveedor proveedor, CancellationToken cancellationToken = default)
    {
        _db.Proveedores.Add(proveedor);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Proveedor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Proveedores
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Proveedor> Items, int TotalCount)> GetListAsync(
        string? search = null,
        int page = 1,
        int pageSize = 20,
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Proveedores.AsQueryable();

        if (!incluirInactivos)
            query = query.Where(p => p.Estado == EstadoProveedor.Activo);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(searchLower) ||
                p.Giro.ToLower().Contains(searchLower) ||
                p.Rut.Numero.ToString().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Nombre)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task UpdateAsync(Proveedor proveedor, CancellationToken cancellationToken = default)
    {
        _db.Proveedores.Update(proveedor);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByRutAsync(int rutNumero, CancellationToken cancellationToken = default)
    {
        return await _db.Proveedores
            .AnyAsync(p => p.Rut.Numero == rutNumero, cancellationToken);
    }
}
