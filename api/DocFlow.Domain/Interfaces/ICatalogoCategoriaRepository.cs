using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface ICatalogoCategoriaRepository
{
    Task<IReadOnlyList<CatalogoCategoria>> GetAllAsync();
    Task<CatalogoCategoria?> GetByIdAsync(int catCod);
    Task<bool> ExistsAsync(int catCod);
    Task CreateAsync(CatalogoCategoria categoria);
    Task UpdateAsync(CatalogoCategoria categoria);
    Task DeleteAsync(CatalogoCategoria categoria);
}
