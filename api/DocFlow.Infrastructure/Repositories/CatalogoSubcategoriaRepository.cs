using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class CatalogoSubcategoriaRepository : ICatalogoSubcategoriaRepository
{
    private readonly DocFlowDbContext _db;

    public CatalogoSubcategoriaRepository(DocFlowDbContext db) => _db = db;

    public async Task<IReadOnlyList<CatalogoSubcategoria>> GetAllAsync(int? catCod = null)
    {
        var query = _db.CatalogoSubcategorias
            .Include(x => x.Categoria)
            .AsQueryable();

        if (catCod.HasValue)
            query = query.Where(x => x.CatCod == catCod.Value);

        return await query
            .OrderBy(x => x.CatCod)
            .ThenBy(x => x.SubcatNombre)
            .ToListAsync();
    }

    public async Task<CatalogoSubcategoria?> GetByIdAsync(int catCod, short idSubcategoria)
        => await _db.CatalogoSubcategorias
            .Include(x => x.Categoria)
            .FirstOrDefaultAsync(x => x.CatCod == catCod && x.IdSubcategoria == idSubcategoria);

    public Task<bool> ExistsAsync(int catCod, short idSubcategoria)
        => _db.CatalogoSubcategorias.AnyAsync(x => x.CatCod == catCod && x.IdSubcategoria == idSubcategoria);

    public async Task CreateAsync(CatalogoSubcategoria subcategoria)
    {
        _db.CatalogoSubcategorias.Add(subcategoria);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CatalogoSubcategoria subcategoria)
    {
        _db.CatalogoSubcategorias.Update(subcategoria);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(CatalogoSubcategoria subcategoria)
    {
        _db.CatalogoSubcategorias.Remove(subcategoria);
        await _db.SaveChangesAsync();
    }
}
