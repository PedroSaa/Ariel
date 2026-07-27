using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class CatalogoCategoriaRepository : ICatalogoCategoriaRepository
{
    private readonly DocFlowDbContext _db;

    public CatalogoCategoriaRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogoCategoria>> GetAllAsync()
        => await _db.CatalogoCategorias
            .Include(x => x.Subcategorias)
            .OrderBy(x => x.CatDesc)
            .ToListAsync();

    public async Task<CatalogoCategoria?> GetByIdAsync(int catCod)
        => await _db.CatalogoCategorias
            .Include(x => x.Subcategorias)
            .FirstOrDefaultAsync(x => x.CatCod == catCod);

    public Task<bool> ExistsAsync(int catCod)
        => _db.CatalogoCategorias.AnyAsync(x => x.CatCod == catCod);

    public async Task CreateAsync(CatalogoCategoria categoria)
    {
        _db.CatalogoCategorias.Add(categoria);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CatalogoCategoria categoria)
    {
        _db.CatalogoCategorias.Update(categoria);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(CatalogoCategoria categoria)
    {
        _db.CatalogoCategorias.Remove(categoria);
        await _db.SaveChangesAsync();
    }
}
