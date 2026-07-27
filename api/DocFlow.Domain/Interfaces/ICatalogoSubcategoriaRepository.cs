using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ICatalogoSubcategoriaRepository
{
    Task<IReadOnlyList<CatalogoSubcategoria>> GetAllAsync(int? catCod = null);
    Task<CatalogoSubcategoria?> GetByIdAsync(int catCod, short idSubcategoria);
    Task<bool> ExistsAsync(int catCod, short idSubcategoria);
    Task CreateAsync(CatalogoSubcategoria subcategoria);
    Task UpdateAsync(CatalogoSubcategoria subcategoria);
    Task DeleteAsync(CatalogoSubcategoria subcategoria);
}
