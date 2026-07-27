using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IDepartamentoRepository
{
    Task<IReadOnlyList<Departamento>> GetAllAsync(bool? activo);
    Task<Departamento?> GetByIdAsync(Guid id);
    Task CreateAsync(Departamento dep);
    Task UpdateAsync(Departamento dep);
    Task<bool> ExistsByNombreAsync(string nombre);
    Task<bool> ExistsByCodigoAsync(string codigo);
    Task DeleteAsync(Departamento dep);
}
